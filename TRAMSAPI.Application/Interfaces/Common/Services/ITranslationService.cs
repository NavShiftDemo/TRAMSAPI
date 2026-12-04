namespace TRAMSAPI.Application.Interfaces;

public interface ITranslationService
{
    Task<Dictionary<string, string>> TranslateBatchAsync(
        IReadOnlyList<string> texts,
        string targetLanguage,
        string sourceLanguage = "auto",
        CancellationToken cancellationToken = default);
}
