using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Menu;

namespace TRAMSAPI.Application.Interfaces;

public interface IMenuService
{
    Task<ServiceResult<MenuResponseDto>> CreateMenuAsync(CreateMenuRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<PagedResultDto<MenuResponseDto>>> GetAllMenusAsync(PaginationFilterDto? filter = null, CancellationToken cancellationToken = default);
    Task<ServiceResult<MenuResponseDto>> GetMenuByIdAsync(long menuId, CancellationToken cancellationToken = default);
    Task<ServiceResult<MenuResponseDto>> UpdateMenuAsync(long menuId, UpdateMenuRequestDto request, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> UpdateMenuStatusAsync(long menuId, bool isActive, CancellationToken cancellationToken = default);
    Task<ServiceResult<bool>> DeleteMenuAsync(long menuId, CancellationToken cancellationToken = default);
}
