using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleService
{
    Task<ServiceResult<VehicleResponseDto>> CreateAsync(CreateVehicleDto dto);
    Task<ServiceResult<PagedResultDto<VehicleResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null);
    Task<ServiceResult<VehicleResponseDto>> GetByIdAsync(long id, long tenantId);
    Task<ServiceResult<VehicleResponseDto>> UpdateAsync(long id, long tenantId, UpdateVehicleDto dto);
    Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId);
}
