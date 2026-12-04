using System.ComponentModel.DataAnnotations;

namespace TRAMSAPI.Application.DTOs.System;

public class TranslateBatchRequestDto
{
    [Required]
    [MaxLength(15)]
    public string TargetLanguage { get; set; } = "en";

    [MaxLength(15)]
    public string? SourceLanguage { get; set; } = "auto";

    [Required]
    [MinLength(1)]
    [MaxLength(100)]
    public List<string> Texts { get; set; } = new();
}

public class TranslateBatchResponseDto
{
    public string TargetLanguage { get; set; } = "en";
    public Dictionary<string, string> Translations { get; set; } = new();
}
