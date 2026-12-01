using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateFuelTypeDto
{
    public long TenantId { get; set; }
    public string FuelName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
}

public class UpdateFuelTypeDto
{
    public string FuelName { get; set; } = string.Empty;
    public VehicleMasterStatus Status { get; set; }
    public long UpdatedBy { get; set; }
}

public class FuelTypeResponseDto
{
    public long FuelTypeId { get; set; }
    public string FuelName { get; set; } = string.Empty;
    public VehicleMasterStatus Status { get; set; }
}
