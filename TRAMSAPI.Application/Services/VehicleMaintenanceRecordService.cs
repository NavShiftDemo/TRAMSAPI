using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.VehicleMaintenanceRecords;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

/// <summary>
/// Business logic service managing <see cref="VehicleMaintenanceRecord"/> operations.
/// </summary>
public class VehicleMaintenanceRecordService : BaseService, IVehicleMaintenanceRecordService
{
    private readonly IVehicleMaintenanceRecordRepository _repository;

    public VehicleMaintenanceRecordService(
        IVehicleMaintenanceRecordRepository repository,
        ILogger<VehicleMaintenanceRecordService> logger) : base(logger)
    {
        _repository = repository;
    }

    public async Task<MaintenanceResult<IReadOnlyList<VehicleMaintenanceRecordDto>>> GetAllAsync(
        long? tenantId = null,
        long? vehicleId = null,
        long? maintenanceTypeId = null,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                return MaintenanceResult<IReadOnlyList<VehicleMaintenanceRecordDto>>.BadRequest(
                    "fromDate cannot be later than toDate.");
            }

            var items = await _repository.GetAllAsync(
                tenantId,
                vehicleId,
                maintenanceTypeId,
                fromDate,
                toDate,
                cancellationToken);

            return MaintenanceResult<IReadOnlyList<VehicleMaintenanceRecordDto>>.Ok(items.Select(MapToDto).ToList());
        }
        catch (Exception ex)
        {
            return HandleException<IReadOnlyList<VehicleMaintenanceRecordDto>>(
                ex,
                "retrieving vehicle maintenance records",
                cancellationToken);
        }
    }

    public async Task<MaintenanceResult<VehicleMaintenanceRecordDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, trackChanges: false, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<VehicleMaintenanceRecordDto>.NotFound(
                    $"Vehicle maintenance record with ID {id} was not found.");
            }

            return MaintenanceResult<VehicleMaintenanceRecordDto>.Ok(MapToDto(entity));
        }
        catch (Exception ex)
        {
            return HandleException<VehicleMaintenanceRecordDto>(
                ex,
                $"retrieving vehicle maintenance record {id}",
                cancellationToken);
        }
    }

    public async Task<MaintenanceResult<VehicleMaintenanceRecordDto>> CreateAsync(
        CreateVehicleMaintenanceRecordRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var validationError = await ValidateRecordAsync(
                request.TenantId,
                request.VehicleId,
                request.MaintenanceTypeId,
                request.ServiceReading,
                request.NextServiceReading,
                cancellationToken);

            if (validationError is not null)
            {
                return MaintenanceResult<VehicleMaintenanceRecordDto>.BadRequest(validationError);
            }

            var entity = new VehicleMaintenanceRecord
            {
                TenantId = request.TenantId,
                VehicleId = request.VehicleId,
                MaintenanceTypeId = request.MaintenanceTypeId,
                ServiceDate = request.ServiceDate,
                ServiceReading = request.ServiceReading,
                ServicePerformedBy = NormalizeOptional(request.ServicePerformedBy),
                ServiceProviderName = NormalizeOptional(request.ServiceProviderName),
                Description = NormalizeOptional(request.Description),
                NextServiceReading = request.NextServiceReading,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            var created = await _repository.AddAsync(entity, cancellationToken);
            var loaded = await _repository.GetByIdAsync(created.VehicleMaintenanceRecordId, trackChanges: false, cancellationToken) ?? created;
            return MaintenanceResult<VehicleMaintenanceRecordDto>.Created(
                MapToDto(loaded),
                "Vehicle maintenance record created successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<VehicleMaintenanceRecordDto>(
                ex,
                "creating vehicle maintenance record",
                cancellationToken);
        }
    }

    public async Task<MaintenanceResult<VehicleMaintenanceRecordDto>> UpdateAsync(
        long id,
        UpdateVehicleMaintenanceRecordRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, trackChanges: true, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<VehicleMaintenanceRecordDto>.NotFound(
                    $"Vehicle maintenance record with ID {id} was not found.");
            }

            var validationError = await ValidateRecordAsync(
                entity.TenantId,
                request.VehicleId,
                request.MaintenanceTypeId,
                request.ServiceReading,
                request.NextServiceReading,
                cancellationToken);

            if (validationError is not null)
            {
                return MaintenanceResult<VehicleMaintenanceRecordDto>.BadRequest(validationError);
            }

            entity.VehicleId = request.VehicleId;
            entity.MaintenanceTypeId = request.MaintenanceTypeId;
            entity.ServiceDate = request.ServiceDate;
            entity.ServiceReading = request.ServiceReading;
            entity.ServicePerformedBy = NormalizeOptional(request.ServicePerformedBy);
            entity.ServiceProviderName = NormalizeOptional(request.ServiceProviderName);
            entity.Description = NormalizeOptional(request.Description);
            entity.NextServiceReading = request.NextServiceReading;

            await _repository.UpdateAsync(entity, cancellationToken);

            var updated = await _repository.GetByIdAsync(id, trackChanges: false, cancellationToken) ?? entity;
            return MaintenanceResult<VehicleMaintenanceRecordDto>.Ok(
                MapToDto(updated),
                "Vehicle maintenance record updated successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<VehicleMaintenanceRecordDto>(
                ex,
                $"updating vehicle maintenance record {id}",
                cancellationToken);
        }
    }

    public async Task<MaintenanceResult<object?>> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        try
        {
            var entity = await _repository.GetByIdAsync(id, trackChanges: true, cancellationToken);
            if (entity is null)
            {
                return MaintenanceResult<object?>.NotFound(
                    $"Vehicle maintenance record with ID {id} was not found.");
            }

            if (await _repository.HasExpensesAsync(id, cancellationToken))
            {
                return MaintenanceResult<object?>.Conflict(
                    $"Cannot delete vehicle maintenance record {id} because it is referenced by existing expenses.");
            }

            await _repository.DeleteAsync(entity, cancellationToken);
            return MaintenanceResult<object?>.Ok(null, "Vehicle maintenance record deleted successfully.");
        }
        catch (Exception ex)
        {
            return HandleException<object?>(
                ex,
                $"deleting vehicle maintenance record {id}",
                cancellationToken);
        }
    }

    private async Task<string?> ValidateRecordAsync(
        long tenantId,
        long vehicleId,
        long maintenanceTypeId,
        decimal? serviceReading,
        decimal? nextServiceReading,
        CancellationToken cancellationToken)
    {
        if (serviceReading.HasValue && nextServiceReading.HasValue && nextServiceReading.Value < serviceReading.Value)
        {
            return "NextServiceReading cannot be less than ServiceReading.";
        }

        if (!await _repository.VehicleExistsAsync(vehicleId, tenantId, cancellationToken))
        {
            return $"Vehicle {vehicleId} was not found for tenant {tenantId}.";
        }

        if (!await _repository.MaintenanceTypeExistsAsync(maintenanceTypeId, tenantId, cancellationToken))
        {
            return $"MaintenanceType {maintenanceTypeId} was not found for tenant {tenantId}.";
        }

        return null;
    }

    private static VehicleMaintenanceRecordDto MapToDto(VehicleMaintenanceRecord entity) => new()
    {
        VehicleMaintenanceRecordId = entity.VehicleMaintenanceRecordId,
        TenantId = entity.TenantId,
        VehicleId = entity.VehicleId,
        VehicleNumber = entity.Vehicle?.VehicleNumber,
        MaintenanceTypeId = entity.MaintenanceTypeId,
        MaintenanceName = entity.MaintenanceType?.MaintenanceName,
        ServiceDate = entity.ServiceDate,
        ServiceReading = entity.ServiceReading,
        ServicePerformedBy = entity.ServicePerformedBy,
        ServiceProviderName = entity.ServiceProviderName,
        Description = entity.Description,
        NextServiceReading = entity.NextServiceReading,
        CreatedAt = entity.CreatedAt,
        CreatedBy = entity.CreatedBy
    };
}
