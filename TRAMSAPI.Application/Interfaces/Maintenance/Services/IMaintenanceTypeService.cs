using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;

namespace TRAMSAPI.Application.Interfaces;

public interface IMaintenanceTypeService
{
    Task<ServiceResult<PagedResultDto<MaintenanceTypeDto>>> GetAllAsync(
        long tenantId,
        bool? isActive = null,
        PaginationFilterDto? filter = null,
        CancellationToken cancellationToken = default);
    Task<ServiceResult<MaintenanceTypeDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<ServiceResult<MaintenanceTypeDto>> CreateAsync(CreateMaintenanceTypeRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<MaintenanceTypeDto>> UpdateAsync(long id, UpdateMaintenanceTypeRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<object?>> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
