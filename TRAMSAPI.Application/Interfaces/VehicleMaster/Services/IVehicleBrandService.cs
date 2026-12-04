using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleBrandService
{
    Task<ServiceResult<VehicleBrandResponseDto>> CreateAsync(CreateVehicleBrandDto dto);
    Task<ServiceResult<PagedResultDto<VehicleBrandResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null);
    Task<ServiceResult<VehicleBrandResponseDto>> GetByIdAsync(long id, long tenantId);
    Task<ServiceResult<VehicleBrandResponseDto>> UpdateAsync(long id, long tenantId, UpdateVehicleBrandDto dto, bool isDeveloper = false);
    Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId, bool isDeveloper = false);
}
