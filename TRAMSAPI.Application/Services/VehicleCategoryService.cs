using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.Services;

public class VehicleCategoryService : IVehicleCategoryService
{
    private readonly IVehicleCategoryRepository _repository;

    public VehicleCategoryService(IVehicleCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<VehicleCategoryResponseDto> CreateAsync(CreateVehicleCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CategoryName))
            throw new ArgumentException("Category name is required.");

        var exists = await _repository.ExistsAsync(dto.CategoryName.Trim(), dto.TenantId);
        if (exists)
            throw new InvalidOperationException($"A vehicle category with name '{dto.CategoryName}' already exists.");

        var entity = new VehicleCategory
        {
            TenantId = dto.TenantId,
            CategoryName = dto.CategoryName.Trim(),
            Description = dto.Description?.Trim(),
            Status = VehicleMasterStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        var created = await _repository.CreateAsync(entity);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<VehicleCategoryResponseDto>> GetAllAsync(long tenantId)
    {
        var entities = await _repository.GetAllAsync(tenantId);
        return entities.Select(MapToResponse);
    }

    public async Task<VehicleCategoryResponseDto?> GetByIdAsync(long id, long tenantId)
    {
        var entity = await _repository.GetByIdAsync(id, tenantId);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<VehicleCategoryResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CategoryName))
            throw new ArgumentException("Category name is required.");
        if (!Enum.IsDefined(dto.Status))
            throw new ArgumentException("Status must be 0 (Inactive), 1 (Active), or 2 (Deleted).", nameof(dto));

        var entity = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Vehicle category with ID {id} not found.");

        var exists = await _repository.ExistsAsync(dto.CategoryName.Trim(), tenantId, id);
        if (exists)
            throw new InvalidOperationException($"A vehicle category with name '{dto.CategoryName}' already exists.");

        entity.CategoryName = dto.CategoryName.Trim();
        entity.Description = dto.Description?.Trim();
        entity.Status = dto.Status;

        var updated = await _repository.UpdateAsync(entity);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var deleted = await _repository.DeleteAsync(id, tenantId);
        if (!deleted)
            throw new KeyNotFoundException($"Vehicle category with ID {id} not found.");

        return true;
    }

    private static VehicleCategoryResponseDto MapToResponse(VehicleCategory entity) => new()
    {
        VehicleCategoryId = entity.VehicleCategoryId,
        CategoryName = entity.CategoryName,
        Description = entity.Description,
        Status = entity.Status
    };
}
