using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleCategoryService
{
    Task<ServiceResult<VehicleCategoryResponseDto>> CreateAsync(CreateVehicleCategoryDto dto);
    Task<ServiceResult<PagedResultDto<VehicleCategoryResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null);
    Task<ServiceResult<VehicleCategoryResponseDto>> GetByIdAsync(long id, long tenantId);
    Task<ServiceResult<VehicleCategoryResponseDto>> UpdateAsync(long id, long tenantId, UpdateVehicleCategoryDto dto, bool isDeveloper = false);
    Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId, bool isDeveloper = false);
}
