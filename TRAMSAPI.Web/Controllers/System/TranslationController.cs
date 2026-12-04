using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.System;

[Route("api/system/translate")]
[AllowAnonymous]
public class TranslationController : ApiControllerBase
{
    private readonly ITranslationService _translationService;

    public TranslationController(ITranslationService translationService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _translationService = translationService;
    }

    [HttpPost]
    public async Task<IActionResult> TranslateBatch(
        [FromBody] TranslateBatchRequestDto request,
        CancellationToken cancellationToken)
    {
        var translations = await _translationService.TranslateBatchAsync(
            request.Texts,
            request.TargetLanguage,
            request.SourceLanguage ?? "auto",
            cancellationToken);

        return OkResponse(new TranslateBatchResponseDto
        {
            TargetLanguage = request.TargetLanguage,
            Translations = translations
        }, "Translated successfully.");
    }
}
