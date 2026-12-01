using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

/// <summary>
/// Business logic service managing <see cref="MaintenanceType"/> operations.
/// </summary>
public class MaintenanceTypeService : BaseService, IMaintenanceTypeService
{
    private readonly IMaintenanceTypeRepository _repository;

    public MaintenanceTypeService(
        IMaintenanceTypeRepository repository,
        ILogger<MaintenanceTypeService> logger) : base(logger)
    {
        _repository = repository;
    }

    public async Task<MaintenanceResult<IReadOnlyList<MaintenanceTypeDto>>> GetAllAsync(
        long? tenantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var items = await _repository.GetAllAsync(tenantId, isActive, cancellationToken);
            return MaintenanceResult<IReadOnlyList<MaintenanceTypeDto>>.Ok(items.Select(MapToDto).ToList());
        }
        catch (Exception ex)
        {
            return HandleException<IReadOnlyList<MaintenanceTypeDto>>(ex, "retrieving maintenance types", cancellationToken);
        }
    }

    public async Task<MaintenanceResult<MaintenanceTypeDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<MaintenanceTypeDto>.NotFound($"Maintenance type with ID {id} was not found.");
            }

            return MaintenanceResult<MaintenanceTypeDto>.Ok(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return HandleException<MaintenanceTypeDto>(ex, $"retrieving maintenance type {id}", cancellationToken);
        }
    }

    public async Task<MaintenanceResult<MaintenanceTypeDto>> CreateAsync(
        CreateMaintenanceTypeRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var normalizedName = request.MaintenanceName.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return MaintenanceResult<MaintenanceTypeDto>.BadRequest("MaintenanceName cannot be empty.");
            }

            if (!await _repository.TenantExistsAsync(request.TenantId, cancellationToken))
            {
                return MaintenanceResult<MaintenanceTypeDto>.BadRequest($"Tenant {request.TenantId} was not found.");
            }

            if (await _repository.ExistsByNameAsync(request.TenantId, normalizedName, cancellationToken: cancellationToken))
            {
                return MaintenanceResult<MaintenanceTypeDto>.Conflict(
                    $"Maintenance type '{normalizedName}' already exists for tenant {request.TenantId}.");
            }

            var entity = new MaintenanceType
            {
                TenantId = request.TenantId,
                MaintenanceName = normalizedName,
                Description = NormalizeOptional(request.Description),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            var created = await _repository.AddAsync(entity, cancellationToken);
            return MaintenanceResult<MaintenanceTypeDto>.Created(MapToDto(created), "Maintenance type created successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<MaintenanceTypeDto>(ex, "creating maintenance type", cancellationToken);
        }
    }

    public async Task<MaintenanceResult<MaintenanceTypeDto>> UpdateAsync(
        long id,
        UpdateMaintenanceTypeRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<MaintenanceTypeDto>.NotFound($"Maintenance type with ID {id} was not found.");
            }

            var normalizedName = request.MaintenanceName.Trim();
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                return MaintenanceResult<MaintenanceTypeDto>.BadRequest("MaintenanceName cannot be empty.");
            }

            if (await _repository.ExistsByNameAsync(entity.TenantId, normalizedName, excludeId: id, cancellationToken: cancellationToken))
            {
                return MaintenanceResult<MaintenanceTypeDto>.Conflict(
                    $"Maintenance type '{normalizedName}' already exists for tenant {entity.TenantId}.");
            }

            entity.MaintenanceName = normalizedName;
            entity.Description = NormalizeOptional(request.Description);
            entity.IsActive = request.IsActive;

            await _repository.UpdateAsync(entity, cancellationToken);
            return MaintenanceResult<MaintenanceTypeDto>.Ok(MapToDto(entity), "Maintenance type updated successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<MaintenanceTypeDto>(ex, $"updating maintenance type {id}", cancellationToken);
        }
    }

    public async Task<MaintenanceResult<object?>> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<object?>.NotFound($"Maintenance type with ID {id} was not found.");
            }

            if (await _repository.HasMaintenanceRecordsAsync(id, cancellationToken))
            {
                return MaintenanceResult<object?>.Conflict(
                    $"Cannot delete maintenance type {id} because it is referenced by existing vehicle maintenance records.");
            }

            await _repository.DeleteAsync(entity, cancellationToken);
            return MaintenanceResult<object?>.Ok(null, "Maintenance type deleted successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<object?>(ex, $"deleting maintenance type {id}", cancellationToken);
        }
    }

    private static MaintenanceTypeDto MapToDto(MaintenanceType entity) => new()
    {
        MaintenanceTypeId = entity.MaintenanceTypeId,
        TenantId = entity.TenantId,
        MaintenanceName = entity.MaintenanceName,
        Description = entity.Description,
        IsActive = entity.IsActive,
        CreatedAt = entity.CreatedAt,
        CreatedBy = entity.CreatedBy
    };
}
