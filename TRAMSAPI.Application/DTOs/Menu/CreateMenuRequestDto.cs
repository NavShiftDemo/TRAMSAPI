using System.ComponentModel.DataAnnotations;

namespace TRAMSAPI.Application.DTOs.Menu;

public class CreateMenuRequestDto
{
    [Required]
    [StringLength(100)]
    public string MenuName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string MenuKey { get; set; } = string.Empty;
}
