using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.Services;

public class VehicleBrandService : IVehicleBrandService
{
    private readonly IVehicleBrandRepository _repository;

    public VehicleBrandService(IVehicleBrandRepository repository)
    {
        _repository = repository;
    }

    public async Task<VehicleBrandResponseDto> CreateAsync(CreateVehicleBrandDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.BrandName))
            throw new ArgumentException("Brand name is required.");

        var exists = await _repository.ExistsAsync(dto.BrandName.Trim(), dto.TenantId);
        if (exists)
            throw new InvalidOperationException($"A vehicle brand with name '{dto.BrandName}' already exists.");

        var entity = new VehicleBrand
        {
            TenantId = dto.TenantId,
            BrandName = dto.BrandName.Trim(),
            Description = dto.Description?.Trim(),
            Status = VehicleMasterStatus.Active,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = dto.CreatedBy
        };

        var created = await _repository.CreateAsync(entity);
        return MapToResponse(created);
    }

    public async Task<IEnumerable<VehicleBrandResponseDto>> GetAllAsync(long tenantId)
    {
        var entities = await _repository.GetAllAsync(tenantId);
        return entities.Select(MapToResponse);
    }

    public async Task<VehicleBrandResponseDto?> GetByIdAsync(long id, long tenantId)
    {
        var entity = await _repository.GetByIdAsync(id, tenantId);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<VehicleBrandResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleBrandDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.BrandName))
            throw new ArgumentException("Brand name is required.");
        if (!Enum.IsDefined(dto.Status))
            throw new ArgumentException("Status must be 0 (Inactive), 1 (Active), or 2 (Deleted).", nameof(dto));

        var entity = await _repository.GetByIdAsync(id, tenantId)
            ?? throw new KeyNotFoundException($"Vehicle brand with ID {id} not found.");

        var exists = await _repository.ExistsAsync(dto.BrandName.Trim(), tenantId, id);
        if (exists)
            throw new InvalidOperationException($"A vehicle brand with name '{dto.BrandName}' already exists.");

        entity.BrandName = dto.BrandName.Trim();
        entity.Description = dto.Description?.Trim();
        entity.Status = dto.Status;

        var updated = await _repository.UpdateAsync(entity);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var deleted = await _repository.DeleteAsync(id, tenantId);
        if (!deleted)
            throw new KeyNotFoundException($"Vehicle brand with ID {id} not found.");

        return true;
    }

    private static VehicleBrandResponseDto MapToResponse(VehicleBrand entity) => new()
    {
        VehicleBrandId = entity.VehicleBrandId,
        BrandName = entity.BrandName,
        Description = entity.Description,
        Status = entity.Status
    };
}
