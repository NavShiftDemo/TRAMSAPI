using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class VehicleService : BaseService, IVehicleService
{
    private readonly IVehicleRepository _repository;

    public VehicleService(IVehicleRepository repository, ILogger<VehicleService> logger)
        : base(logger)
    {
        _repository = repository;
    }

    public Task<ServiceResult<VehicleResponseDto>> CreateAsync(CreateVehicleDto dto) =>
        ExecuteAsync(async () =>
        {
            var vehicleNumber = dto.VehicleNumber.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(vehicleNumber))
                return ServiceResult<VehicleResponseDto>.BadRequest("Vehicle number is required.");

            if (await _repository.VehicleNumberExistsAsync(vehicleNumber, dto.TenantId))
                return ServiceResult<VehicleResponseDto>.Conflict($"Vehicle with number '{vehicleNumber}' already exists.");

            var refError = await ValidateReferencesAsync(dto.VehicleTypeId, dto.VehicleBrandId, dto.FuelTypeId, dto.TenantId);
            if (refError != null)
                return ServiceResult<VehicleResponseDto>.NotFound(refError);

            var entity = new Vehicle
            {
                TenantId = dto.TenantId,
                VehicleTypeId = dto.VehicleTypeId,
                VehicleBrandId = dto.VehicleBrandId,
                FuelTypeId = dto.FuelTypeId,
                VehicleNumber = vehicleNumber,
                ModelName = NormalizeOptional(dto.ModelName),
                ManufacturingYear = dto.ManufacturingYear,
                PurchaseDate = dto.PurchaseDate,
                PurchasePrice = dto.PurchasePrice,
                CurrentKilometers = dto.CurrentKilometers,
                TopSpeed = dto.TopSpeed,
                IsImplement = dto.IsImplement,
                OwnershipType = dto.OwnershipType,
                VehicleStatus = dto.VehicleStatus,
                ImageUrl = NormalizeOptional(dto.ImageUrl),
                Description = NormalizeOptional(dto.Description),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy
            };

            var created = await _repository.CreateAsync(entity);
            var loaded = await _repository.GetByIdAsync(created.VehicleId, dto.TenantId) ?? created;
            return ServiceResult<VehicleResponseDto>.Created(MapToResponse(loaded), "Vehicle created successfully.");
        }, "creating vehicle");

    public Task<ServiceResult<PagedResultDto<VehicleResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null) =>
        ExecuteAsync(async () =>
        {
            var effectiveFilter = filter ?? new PaginationFilterDto();
            var entities = (await _repository.GetAllAsync(tenantId)).ToList();

            if (effectiveFilter.NormalizedSearch is { } search)
            {
                entities = entities.Where(v =>
                    v.VehicleNumber.ToLowerInvariant().Contains(search) ||
                    (v.ModelName != null && v.ModelName.ToLowerInvariant().Contains(search)) ||
                    (v.Brand?.BrandName != null && v.Brand.BrandName.ToLowerInvariant().Contains(search)) ||
                    (v.VehicleType?.TypeName != null && v.VehicleType.TypeName.ToLowerInvariant().Contains(search))).ToList();
            }

            return ServiceResult<PagedResultDto<VehicleResponseDto>>.Ok(
                ToPagedResult(entities, effectiveFilter, MapToResponse));
        }, "retrieving vehicles");

    public Task<ServiceResult<VehicleResponseDto>> GetByIdAsync(long id, long tenantId) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repository.GetByIdAsync(id, tenantId);
            return entity == null
                ? ServiceResult<VehicleResponseDto>.NotFound($"Vehicle with ID {id} not found.")
                : ServiceResult<VehicleResponseDto>.Ok(MapToResponse(entity));
        }, $"retrieving vehicle {id}");

    public Task<ServiceResult<VehicleResponseDto>> UpdateAsync(long id, long tenantId, UpdateVehicleDto dto) =>
        ExecuteAsync(async () =>
        {
            var vehicleNumber = dto.VehicleNumber.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(vehicleNumber))
                return ServiceResult<VehicleResponseDto>.BadRequest("Vehicle number is required.");

            var entity = await _repository.GetByIdAsync(id, tenantId);
            if (entity == null)
                return ServiceResult<VehicleResponseDto>.NotFound($"Vehicle with ID {id} not found.");

            if (await _repository.VehicleNumberExistsAsync(vehicleNumber, tenantId, id))
                return ServiceResult<VehicleResponseDto>.Conflict($"Vehicle with number '{vehicleNumber}' already exists.");

            var refError = await ValidateReferencesAsync(dto.VehicleTypeId, dto.VehicleBrandId, dto.FuelTypeId, tenantId);
            if (refError != null)
                return ServiceResult<VehicleResponseDto>.NotFound(refError);

            entity.VehicleTypeId = dto.VehicleTypeId;
            entity.VehicleBrandId = dto.VehicleBrandId;
            entity.FuelTypeId = dto.FuelTypeId;
            entity.VehicleNumber = vehicleNumber;
            entity.ModelName = NormalizeOptional(dto.ModelName);
            entity.ManufacturingYear = dto.ManufacturingYear;
            entity.PurchaseDate = dto.PurchaseDate;
            entity.PurchasePrice = dto.PurchasePrice;
            entity.CurrentKilometers = dto.CurrentKilometers;
            entity.TopSpeed = dto.TopSpeed;
            entity.IsImplement = dto.IsImplement;
            entity.OwnershipType = dto.OwnershipType;
            entity.VehicleStatus = dto.VehicleStatus;
            entity.ImageUrl = NormalizeOptional(dto.ImageUrl);
            entity.Description = NormalizeOptional(dto.Description);
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = dto.UpdatedBy;

            var updated = await _repository.UpdateAsync(entity);
            return ServiceResult<VehicleResponseDto>.Ok(MapToResponse(updated), "Vehicle updated successfully.");
        }, $"updating vehicle {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId) =>
        ExecuteAsync(async () =>
        {
            var deleted = await _repository.DeleteAsync(id, tenantId);
            return deleted
                ? ServiceResult<bool>.Ok(true, "Vehicle deleted successfully.")
                : ServiceResult<bool>.NotFound($"Vehicle with ID {id} not found.");
        }, $"deleting vehicle {id}");

    private async Task<string?> ValidateReferencesAsync(long vehicleTypeId, long vehicleBrandId, long fuelTypeId, long tenantId)
    {
        if (!await _repository.VehicleTypeExistsAsync(vehicleTypeId, tenantId))
            return $"Vehicle type with ID {vehicleTypeId} not found.";
        if (!await _repository.VehicleBrandExistsAsync(vehicleBrandId, tenantId))
            return $"Vehicle brand with ID {vehicleBrandId} not found.";
        if (!await _repository.FuelTypeExistsAsync(fuelTypeId, tenantId))
            return $"Fuel type with ID {fuelTypeId} not found.";
        return null;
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
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt,
        UpdatedBy = entity.UpdatedBy
    };
}
