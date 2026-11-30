using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleBrandDto
{
    public long TenantId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long CreatedBy { get; set; }
}

public class UpdateVehicleBrandDto
{
    public string BrandName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
    public long UpdatedBy { get; set; }
}

public class VehicleBrandResponseDto
{
    public long VehicleBrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public VehicleMasterStatus Status { get; set; }
}
