using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Infrastructure.Services;

public class TranslationService : ITranslationService
{
    private static readonly HttpClient SharedHttpClient = new(new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(2)
    })
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    private static readonly HashSet<string> SupportedLanguages = new(StringComparer.OrdinalIgnoreCase)
    {
        "en", "ta", "hi"
    };

    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<TranslationService> _logger;

    public TranslationService(
        IMemoryCache memoryCache,
        ILogger<TranslationService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<Dictionary<string, string>> TranslateBatchAsync(
        IReadOnlyList<string> texts,
        string targetLanguage,
        string sourceLanguage = "auto",
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        if (texts == null || texts.Count == 0)
            return result;

        var normalizedTarget = NormalizeLanguageCode(targetLanguage);
        var distinctTexts = texts
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.Ordinal)
            .Take(100)
            .ToList();

        var toFetch = new List<string>();
        foreach (var text in distinctTexts)
        {
            var cacheKey = $"trams:i18n:{normalizedTarget}:{text}";
            if (_memoryCache.TryGetValue(cacheKey, out string? cached) && !string.IsNullOrEmpty(cached))
            {
                result[text] = cached;
            }
            else if (ShouldSkipTranslation(text, normalizedTarget))
            {
                result[text] = text;
            }
            else
            {
                toFetch.Add(text);
            }
        }

        if (toFetch.Count == 0)
            return result;

        using var semaphore = new SemaphoreSlim(6, 6);
        var translatedMap = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);

        await Task.WhenAll(toFetch.Select(async source =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                var translated = await TranslateSingleAsync(SharedHttpClient, source, sourceLanguage, normalizedTarget, cancellationToken);
                if (!string.IsNullOrWhiteSpace(translated))
                {
                    var trimmed = translated.Trim();
                    translatedMap[source] = trimmed;
                    if (!string.Equals(trimmed, source, StringComparison.Ordinal) || source.All(c => c > 127))
                    {
                        _memoryCache.Set($"trams:i18n:{normalizedTarget}:{source}", trimmed, TimeSpan.FromHours(24));
                    }
                }
                else
                {
                    translatedMap[source] = source;
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Translation fallback used for target {TargetLang}.", normalizedTarget);
            }
            finally
            {
                semaphore.Release();
            }
        }));

        foreach (var kv in translatedMap)
        {
            result[kv.Key] = kv.Value;
        }

        return result;
    }

    private static async Task<string?> TranslateSingleAsync(
        HttpClient client,
        string text,
        string sourceLang,
        string targetLang,
        CancellationToken ct)
    {
        var sl = string.IsNullOrWhiteSpace(sourceLang) ? "auto" : Uri.EscapeDataString(sourceLang.Trim());
        var tl = Uri.EscapeDataString(targetLang);
        var q = Uri.EscapeDataString(text);
        var url = $"https://translate.googleapis.com/translate_a/single?client=gtx&sl={sl}&tl={tl}&dt=t&q={q}";

        using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        reqCts.CancelAfter(TimeSpan.FromSeconds(4));

        var raw = await client.GetStringAsync(url, reqCts.Token);
        using var doc = JsonDocument.Parse(raw);
        if (doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
            return text;

        var segments = doc.RootElement[0];
        if (segments.ValueKind != JsonValueKind.Array)
            return text;

        var parts = new List<string>();
        foreach (var segment in segments.EnumerateArray())
        {
            if (segment.ValueKind == JsonValueKind.Array && segment.GetArrayLength() > 0 && segment[0].ValueKind == JsonValueKind.String)
            {
                parts.Add(segment[0].GetString()!);
            }
        }

        return parts.Count > 0 ? string.Concat(parts) : text;
    }

    private static string NormalizeLanguageCode(string? lang)
    {
        if (string.IsNullOrWhiteSpace(lang)) return "en";
        var code = lang.Trim().Split('-', '_')[0].ToLowerInvariant();
        return SupportedLanguages.Contains(code) ? code : "en";
    }

    private static bool ShouldSkipTranslation(string text, string targetLang)
    {
        // Avoid altering pure codes, vehicle registrations, emails, numeric amounts, or identical Latin text when target is English
        if (text.All(c => char.IsDigit(c) || char.IsPunctuation(c) || char.IsWhiteSpace(c)))
            return true;

        if (text.Contains('@') && !text.Contains(' '))
            return true;

        if (text.StartsWith("JOB-", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return true;

        if (targetLang == "en" && text.All(c => c <= 127))
            return true;

        // Avoid re-translating text already in Tamil or Devanagari script
        if (targetLang == "ta" && text.Any(c => c >= '\u0B80' && c <= '\u0BFF') && !text.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
            return true;

        if (targetLang == "hi" && text.Any(c => c >= '\u0900' && c <= '\u097F') && !text.Any(c => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')))
            return true;

        return false;
    }
}
