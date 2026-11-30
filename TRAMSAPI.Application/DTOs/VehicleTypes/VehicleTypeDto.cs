using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleTypeDto
{
    public long TenantId { get; set; }
    public long VehicleCategoryId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long CreatedBy { get; set; }
}

public class UpdateVehicleTypeDto
{
    public long VehicleCategoryId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
    public long UpdatedBy { get; set; }
}

public class VehicleTypeResponseDto
{
    public long VehicleTypeId { get; set; }
    public long VehicleCategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
}
