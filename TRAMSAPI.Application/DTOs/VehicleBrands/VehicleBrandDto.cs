using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleBrandDto
{
    public long? TenantId { get; set; }

    [Required(ErrorMessage = "Brand name is required.")]
    [MaxLength(100, ErrorMessage = "Brand name cannot exceed 100 characters.")]
    public string BrandName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public long CreatedBy { get; set; }
}

public class UpdateVehicleBrandDto
{
    [Required(ErrorMessage = "Brand name is required.")]
    [MaxLength(100, ErrorMessage = "Brand name cannot exceed 100 characters.")]
    public string BrandName { get; set; } = string.Empty;

    [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
    public string? Description { get; set; }

    public VehicleMasterStatus Status { get; set; } = VehicleMasterStatus.Active;
    public long UpdatedBy { get; set; }
}

public class VehicleBrandResponseDto
{
    public long VehicleBrandId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public string BrandName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
    public string StatusLabel => Status.ToString();
}
