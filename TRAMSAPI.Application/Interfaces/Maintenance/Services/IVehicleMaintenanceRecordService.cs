using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.VehicleMaintenanceRecords;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleMaintenanceRecordService
{
    Task<MaintenanceResult<IReadOnlyList<VehicleMaintenanceRecordDto>>> GetAllAsync(
        long? tenantId = null,
        long? vehicleId = null,
        long? maintenanceTypeId = null,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);

    Task<MaintenanceResult<VehicleMaintenanceRecordDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<VehicleMaintenanceRecordDto>> CreateAsync(CreateVehicleMaintenanceRecordRequest request, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<VehicleMaintenanceRecordDto>> UpdateAsync(long id, UpdateVehicleMaintenanceRecordRequest request, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<object?>> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
