using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Infrastructure.Services;

public class IfscLookupService : IIfscLookupService
{
    private static readonly Regex IfscRegex = new(@"^[A-Z]{4}0[A-Z0-9]{6}$", RegexOptions.Compiled);
    private static readonly HttpClient SharedHttpClient = new(new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(2)
    })
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<IfscLookupService> _logger;

    public IfscLookupService(IMemoryCache memoryCache, ILogger<IfscLookupService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<ServiceResult<IfscLookupDto>> LookupAsync(string ifsc, CancellationToken ct = default)
    {
        var code = (ifsc ?? string.Empty).Trim().ToUpperInvariant();
        if (!IfscRegex.IsMatch(code))
        {
            return ServiceResult<IfscLookupDto>.BadRequest("Enter a valid 11-character IFSC code (e.g. SBIN0001234).");
        }

        var cacheKey = $"trams:ifsc:{code}";
        if (_memoryCache.TryGetValue(cacheKey, out IfscLookupDto? cached) && cached != null)
        {
            return ServiceResult<IfscLookupDto>.Ok(cached, "IFSC details fetched successfully.");
        }

        try
        {
            using var reqCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            reqCts.CancelAfter(TimeSpan.FromSeconds(5));

            using var response = await SharedHttpClient.GetAsync(
                $"https://ifsc.razorpay.com/{Uri.EscapeDataString(code)}",
                reqCts.Token);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ServiceResult<IfscLookupDto>.NotFound($"IFSC code '{code}' not found.");
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Razorpay IFSC API returned {StatusCode} for {Ifsc}", (int)response.StatusCode, code);
                return ServiceResult<IfscLookupDto>.ServiceUnavailable("IFSC lookup service is temporarily unavailable.");
            }

            var json = await response.Content.ReadAsStringAsync(reqCts.Token);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var dto = new IfscLookupDto
            {
                Ifsc = GetString(root, "IFSC") ?? code,
                Bank = GetString(root, "BANK") ?? string.Empty,
                Branch = GetString(root, "BRANCH") ?? string.Empty,
                City = GetString(root, "CITY"),
                District = GetString(root, "DISTRICT"),
                State = GetString(root, "STATE"),
                Address = GetString(root, "ADDRESS")
            };

            _memoryCache.Set(cacheKey, dto, TimeSpan.FromHours(24));
            return ServiceResult<IfscLookupDto>.Ok(dto, "IFSC details fetched successfully.");
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to look up IFSC {Ifsc}", code);
            return ServiceResult<IfscLookupDto>.ServiceUnavailable("Unable to reach IFSC lookup service right now.");
        }
    }

    private static string? GetString(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind != JsonValueKind.String)
            return null;

        var val = prop.GetString()?.Trim();
        return string.IsNullOrEmpty(val) ? null : val;
    }
}
