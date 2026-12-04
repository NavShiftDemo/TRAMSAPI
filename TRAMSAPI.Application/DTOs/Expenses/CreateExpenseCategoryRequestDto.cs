using System.ComponentModel.DataAnnotations;

namespace TRAMSAPI.Application.DTOs.Expenses;

public class CreateExpenseCategoryRequestDto
{
    public long? TenantId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }
}
