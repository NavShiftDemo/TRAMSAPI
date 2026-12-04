using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleTypeDto
{
    public long? TenantId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Vehicle category is required.")]
    public long VehicleCategoryId { get; set; }

    [Required(ErrorMessage = "Type name is required.")]
    [MaxLength(100, ErrorMessage = "Type name cannot exceed 100 characters.")]
    public string TypeName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public long CreatedBy { get; set; }
}

public class UpdateVehicleTypeDto
{
    [Range(1, long.MaxValue, ErrorMessage = "Vehicle category is required.")]
    public long VehicleCategoryId { get; set; }

    [Required(ErrorMessage = "Type name is required.")]
    [MaxLength(100, ErrorMessage = "Type name cannot exceed 100 characters.")]
    public string TypeName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public VehicleMasterStatus Status { get; set; } = VehicleMasterStatus.Active;
    public long UpdatedBy { get; set; }
}

public class VehicleTypeResponseDto
{
    public long VehicleTypeId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public long VehicleCategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
    public string StatusLabel => Status.ToString();
}
