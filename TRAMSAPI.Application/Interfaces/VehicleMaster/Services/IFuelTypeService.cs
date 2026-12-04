using TRAMSAPI.Application.DTOs;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IFuelTypeService
{
    Task<ServiceResult<FuelTypeResponseDto>> CreateAsync(CreateFuelTypeDto dto);
    Task<ServiceResult<PagedResultDto<FuelTypeResponseDto>>> GetAllAsync(long tenantId, PaginationFilterDto? filter = null);
    Task<ServiceResult<FuelTypeResponseDto>> GetByIdAsync(long id, long tenantId);
    Task<ServiceResult<FuelTypeResponseDto>> UpdateAsync(long id, long tenantId, UpdateFuelTypeDto dto, bool isDeveloper = false);
    Task<ServiceResult<bool>> DeleteAsync(long id, long tenantId, bool isDeveloper = false);
}
