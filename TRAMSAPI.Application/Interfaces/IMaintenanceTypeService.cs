using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;

namespace TRAMSAPI.Application.Interfaces;

public interface IMaintenanceTypeService
{
    Task<MaintenanceResult<IReadOnlyList<MaintenanceTypeDto>>> GetAllAsync(long? tenantId = null, bool? isActive = null, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<MaintenanceTypeDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<MaintenanceTypeDto>> CreateAsync(CreateMaintenanceTypeRequest request, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<MaintenanceTypeDto>> UpdateAsync(long id, UpdateMaintenanceTypeRequest request, CancellationToken cancellationToken = default);
    Task<MaintenanceResult<object?>> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
