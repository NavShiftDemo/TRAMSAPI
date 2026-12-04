using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleTypeService
{
    Task<ServiceResult<VehicleTypeResponseDto>> CreateAsync(CreateVehicleTypeDto dto);
    Task<ServiceResult<PagedResultDto<VehicleTypeResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null);
    Task<ServiceResult<VehicleTypeResponseDto>> GetByIdAsync(long id, long tenantId);
    Task<ServiceResult<VehicleTypeResponseDto>> UpdateAsync(long id, long tenantId, UpdateVehicleTypeDto dto, bool isDeveloper = false);
    Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId, bool isDeveloper = false);
}
