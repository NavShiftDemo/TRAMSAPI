using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.Services;

public class VehicleTypeService : IVehicleTypeService
{
    private readonly IVehicleTypeRepository _repository;

    public VehicleTypeService(IVehicleTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<VehicleTypeResponseDto> CreateAsync(CreateVehicleTypeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TypeName))
            throw new ArgumentException("Type name is required.");

        var categoryExists = await _repository.CategoryExistsAsync(dto.VehicleCategoryId, dto.TenantId);
        if (!categoryExists)
            throw new KeyNotFoundException($"Vehicle category with ID {dto.VehicleCategoryId} not found.");

        var exists = await _repository.ExistsAsync(dto.TypeName.Trim(), dto.TenantId);
        if (exists)
            throw new InvalidOperationException($"A vehicle type with name '{dto.TypeName}' already exists.");

        var entity = new VehicleType
        {
            TenantId = dto.TenantId,
            VehicleCategoryId = dto.VehicleCategoryId,
            TypeName = dto.TypeName.Trim(),
            Description = dto.Description?.Trim(),
            Status = VehicleMasterStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        var created = await _repository.CreateAsync(entity);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<VehicleTypeResponseDto>> GetAllAsync(long tenantId)
    {
        var entities = await _repository.GetAllAsync(tenantId);
        return entities.Select(MapToResponse);
    }

    public async Task<VehicleTypeResponseDto?> GetByIdAsync(long id, long tenantId)
    {
        var entity = await _repository.GetByIdAsync(id, tenantId);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<VehicleTypeResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleTypeDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TypeName))
            throw new ArgumentException("Type name is required.");
        if (!Enum.IsDefined(dto.Status))
            throw new ArgumentException("Status must be 0 (Inactive), 1 (Active), or 2 (Deleted).", nameof(dto));

        var entity = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Vehicle type with ID {id} not found.");

        var categoryExists = await _repository.CategoryExistsAsync(dto.VehicleCategoryId, tenantId);
        if (!categoryExists)
            throw new KeyNotFoundException($"Vehicle category with ID {dto.VehicleCategoryId} not found.");

        var exists = await _repository.ExistsAsync(dto.TypeName.Trim(), tenantId, id);
        if (exists)
            throw new InvalidOperationException($"A vehicle type with name '{dto.TypeName}' already exists.");

        entity.VehicleCategoryId = dto.VehicleCategoryId;
        entity.TypeName = dto.TypeName.Trim();
        entity.Description = dto.Description?.Trim();
        entity.Status = dto.Status;

        var updated = await _repository.UpdateAsync(entity);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var deleted = await _repository.DeleteAsync(id, tenantId);
        if (!deleted)
            throw new KeyNotFoundException($"Vehicle type with ID {id} not found.");

        return true;
    }

    private static VehicleTypeResponseDto MapToResponse(VehicleType entity) => new()
    {
        VehicleTypeId = entity.VehicleTypeId,
        VehicleCategoryId = entity.VehicleCategoryId,
        CategoryName = entity.Category?.CategoryName,
        TypeName = entity.TypeName,
        Description = entity.Description,
        Status = entity.Status
    };
}
