using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleCategoryDto
{
    public long? TenantId { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public long CreatedBy { get; set; }
}

public class UpdateVehicleCategoryDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string CategoryName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public VehicleMasterStatus Status { get; set; } = VehicleMasterStatus.Active;
    public long UpdatedBy { get; set; }
}

public class VehicleCategoryResponseDto
{
    public long VehicleCategoryId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
    public string StatusLabel => Status.ToString();
}
