using System.ComponentModel.DataAnnotations;

namespace TRAMSAPI.Application.DTOs.Menu;

public class UpdateMenuRequestDto
{
    [Required]
    [StringLength(100)]
    public string MenuName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string MenuKey { get; set; } = string.Empty;

    public long? ParentMenuId { get; set; }
    public bool IsSystemMenu { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
}
