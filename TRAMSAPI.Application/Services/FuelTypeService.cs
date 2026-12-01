using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.Services;

public class FuelTypeService : IFuelTypeService
{
    private readonly IFuelTypeRepository _repository;

    public FuelTypeService(IFuelTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<FuelTypeResponseDto> CreateAsync(CreateFuelTypeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FuelName))
            throw new ArgumentException("Fuel name is required.");

        var exists = await _repository.ExistsAsync(dto.FuelName.Trim(), dto.TenantId);
        if (exists)
            throw new InvalidOperationException($"A fuel type with name '{dto.FuelName}' already exists.");

        var entity = new FuelType
        {
            TenantId = dto.TenantId,
            FuelName = dto.FuelName.Trim(),
            Status = VehicleMasterStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        var created = await _repository.CreateAsync(entity);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<FuelTypeResponseDto>> GetAllAsync(long tenantId)
    {
        var entities = await _repository.GetAllAsync(tenantId);
        return entities.Select(MapToResponse);
    }

    public async Task<FuelTypeResponseDto?> GetByIdAsync(long id, long tenantId)
    {
        var entity = await _repository.GetByIdAsync(id, tenantId);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<FuelTypeResponseDto> UpdateAsync(long id, long tenantId, UpdateFuelTypeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FuelName))
            throw new ArgumentException("Fuel name is required.");
        if (!Enum.IsDefined(dto.Status))
            throw new ArgumentException("Status must be 0 (Inactive), 1 (Active), or 2 (Deleted).", nameof(dto));

        var entity = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Fuel type with ID {id} not found.");

        var exists = await _repository.ExistsAsync(dto.FuelName.Trim(), tenantId, id);
        if (exists)
            throw new InvalidOperationException($"A fuel type with name '{dto.FuelName}' already exists.");

        entity.FuelName = dto.FuelName.Trim();
        entity.Status = dto.Status;

        var updated = await _repository.UpdateAsync(entity);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var deleted = await _repository.DeleteAsync(id, tenantId);
        if (!deleted)
            throw new KeyNotFoundException($"Fuel type with ID {id} not found.");

        return true;
    }

    private static FuelTypeResponseDto MapToResponse(FuelType entity) => new()
    {
        FuelTypeId = entity.FuelTypeId,
        FuelName = entity.FuelName,
        Status = entity.Status
    };
}
