using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _repository;

    public VehicleService(IVehicleRepository repository)
    {
        _repository = repository;
    }

    public async Task<VehicleResponseDto> CreateAsync(CreateVehicleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.VehicleNumber))
            throw new ArgumentException("Vehicle number is required.");

        var vehicleNumberExists = await _repository.VehicleNumberExistsAsync(dto.VehicleNumber.Trim().ToUpper(), dto.TenantId);
        if (vehicleNumberExists)
            throw new InvalidOperationException($"Vehicle with number '{dto.VehicleNumber}' already exists.");

        var vehicleTypeExists = await _repository.VehicleTypeExistsAsync(dto.VehicleTypeId, dto.TenantId);
        if (!vehicleTypeExists)
            throw new KeyNotFoundException($"Vehicle type with ID {dto.VehicleTypeId} not found.");

        var vehicleBrandExists = await _repository.VehicleBrandExistsAsync(dto.VehicleBrandId, dto.TenantId);
        if (!vehicleBrandExists)
            throw new KeyNotFoundException($"Vehicle brand with ID {dto.VehicleBrandId} not found.");

        var fuelTypeExists = await _repository.FuelTypeExistsAsync(dto.FuelTypeId, dto.TenantId);
        if (!fuelTypeExists)
            throw new KeyNotFoundException($"Fuel type with ID {dto.FuelTypeId} not found.");

        var entity = new Vehicle
        {
            TenantId = dto.TenantId,
            VehicleTypeId = dto.VehicleTypeId,
            VehicleBrandId = dto.VehicleBrandId,
            FuelTypeId = dto.FuelTypeId,
            VehicleNumber = dto.VehicleNumber.Trim().ToUpper(),
            ModelName = dto.ModelName?.Trim(),
            ManufacturingYear = dto.ManufacturingYear,
            PurchaseDate = dto.PurchaseDate,
            PurchasePrice = dto.PurchasePrice,
            CurrentKilometers = dto.CurrentKilometers,
            TopSpeed = dto.TopSpeed,
            IsImplement = dto.IsImplement,
            OwnershipType = dto.OwnershipType,
            VehicleStatus = dto.VehicleStatus,
            ImageUrl = dto.ImageUrl?.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        var created = await _repository.CreateAsync(entity);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<VehicleResponseDto>> GetAllAsync(long tenantId)
    {
        var entities = await _repository.GetAllAsync(tenantId);
        return entities.Select(MapToResponse);
    }

    public async Task<VehicleResponseDto?> GetByIdAsync(long id, long tenantId)
    {
        var entity = await _repository.GetByIdAsync(id, tenantId);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<VehicleResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.VehicleNumber))
            throw new ArgumentException("Vehicle number is required.");

        var entity = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Vehicle with ID {id} not found.");

        var vehicleNumberExists = await _repository.VehicleNumberExistsAsync(dto.VehicleNumber.Trim().ToUpper(), tenantId, id);
        if (vehicleNumberExists)
            throw new InvalidOperationException($"Vehicle with number '{dto.VehicleNumber}' already exists.");

        var vehicleTypeExists = await _repository.VehicleTypeExistsAsync(dto.VehicleTypeId, tenantId);
        if (!vehicleTypeExists)
            throw new KeyNotFoundException($"Vehicle type with ID {dto.VehicleTypeId} not found.");

        var vehicleBrandExists = await _repository.VehicleBrandExistsAsync(dto.VehicleBrandId, tenantId);
        if (!vehicleBrandExists)
            throw new KeyNotFoundException($"Vehicle brand with ID {dto.VehicleBrandId} not found.");

        var fuelTypeExists = await _repository.FuelTypeExistsAsync(dto.FuelTypeId, tenantId);
        if (!fuelTypeExists)
            throw new KeyNotFoundException($"Fuel type with ID {dto.FuelTypeId} not found.");

        entity.VehicleTypeId = dto.VehicleTypeId;
        entity.VehicleBrandId = dto.VehicleBrandId;
        entity.FuelTypeId = dto.FuelTypeId;
        entity.VehicleNumber = dto.VehicleNumber.Trim().ToUpper();
        entity.ModelName = dto.ModelName?.Trim();
        entity.ManufacturingYear = dto.ManufacturingYear;
        entity.PurchaseDate = dto.PurchaseDate;
        entity.PurchasePrice = dto.PurchasePrice;
        entity.CurrentKilometers = dto.CurrentKilometers;
        entity.TopSpeed = dto.TopSpeed;
        entity.IsImplement = dto.IsImplement;
        entity.OwnershipType = dto.OwnershipType;
        entity.VehicleStatus = dto.VehicleStatus;
        entity.ImageUrl = dto.ImageUrl?.Trim();
        entity.Description = dto.Description?.Trim();
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = dto.UpdatedBy;

        var updated = await _repository.UpdateAsync(entity);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        _ = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Vehicle with ID {id} not found.");

        return await _repository.DeleteAsync(id, tenantId);
    }

    private static VehicleResponseDto MapToResponse(Vehicle entity) => new()
    {
        VehicleId = entity.VehicleId,
        TenantId = entity.TenantId,
        VehicleTypeId = entity.VehicleTypeId,
        TypeName = entity.VehicleType?.TypeName,
        VehicleBrandId = entity.VehicleBrandId,
        BrandName = entity.Brand?.BrandName,
        FuelTypeId = entity.FuelTypeId,
        FuelName = entity.FuelType?.FuelName,
        VehicleNumber = entity.VehicleNumber,
        ModelName = entity.ModelName,
        ManufacturingYear = entity.ManufacturingYear,
        PurchaseDate = entity.PurchaseDate,
        PurchasePrice = entity.PurchasePrice,
        CurrentKilometers = entity.CurrentKilometers,
        TopSpeed = entity.TopSpeed,
        IsImplement = entity.IsImplement,
        OwnershipType = entity.OwnershipType,
        VehicleStatus = entity.VehicleStatus,
        ImageUrl = entity.ImageUrl,
        Description = entity.Description,
        UpdatedAt = entity.UpdatedAt,
        UpdatedBy = entity.UpdatedBy
    };
}
