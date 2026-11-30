using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.DTOs;

public class CreateVehicleDto
{
    public long TenantId { get; set; }
    public long VehicleTypeId { get; set; }
    public long VehicleBrandId { get; set; }
    public long FuelTypeId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public int? ManufacturingYear { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? CurrentKilometers { get; set; }
    public decimal? TopSpeed { get; set; }
    public bool IsImplement { get; set; } = false;
    public OwnerShipType OwnershipType { get; set; }
    public Status VehicleStatus { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public long CreatedBy { get; set; }
}

public class UpdateVehicleDto
{
    public long VehicleTypeId { get; set; }
    public long VehicleBrandId { get; set; }
    public long FuelTypeId { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public int? ManufacturingYear { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? CurrentKilometers { get; set; }
    public decimal? TopSpeed { get; set; }
    public bool IsImplement { get; set; }
    public OwnerShipType OwnershipType { get; set; }
    public Status VehicleStatus { get; set; }
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public long UpdatedBy { get; set; }
}

public class VehicleResponseDto
{
    public long VehicleId { get; set; }
    public long TenantId { get; set; }
    public long VehicleTypeId { get; set; }
    public string? TypeName { get; set; }
    public long VehicleBrandId { get; set; }
    public string? BrandName { get; set; }
    public long FuelTypeId { get; set; }
    public string? FuelName { get; set; }
    public string VehicleNumber { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public int? ManufacturingYear { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public decimal? CurrentKilometers { get; set; }
    public decimal? TopSpeed { get; set; }
    public bool IsImplement { get; set; }
    public OwnerShipType OwnershipType { get; set; }
    public string OwnershipTypeLabel => OwnershipType.ToString();
    public Status VehicleStatus { get; set; }
    public string VehicleStatusLabel => VehicleStatus.ToString();
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public long? UpdatedBy { get; set; }
}
