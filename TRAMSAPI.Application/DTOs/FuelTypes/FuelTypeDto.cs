using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateFuelTypeDto
{
    public long? TenantId { get; set; }

    [Required(ErrorMessage = "Fuel name is required.")]
    [MaxLength(50, ErrorMessage = "Fuel name cannot exceed 50 characters.")]
    public string FuelName { get; set; } = string.Empty;

    public long CreatedBy { get; set; }
}

public class UpdateFuelTypeDto
{
    [Required(ErrorMessage = "Fuel name is required.")]
    [MaxLength(50, ErrorMessage = "Fuel name cannot exceed 50 characters.")]
    public string FuelName { get; set; } = string.Empty;

    public VehicleMasterStatus Status { get; set; } = VehicleMasterStatus.Active;
    public long UpdatedBy { get; set; }
}

public class FuelTypeResponseDto
{
    public long FuelTypeId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public string FuelName { get; set; } = string.Empty;
    public VehicleMasterStatus Status { get; set; }
    public string StatusLabel => Status.ToString();
}
