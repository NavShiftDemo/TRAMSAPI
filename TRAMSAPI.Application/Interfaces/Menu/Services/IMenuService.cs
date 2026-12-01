
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Menu;

namespace TRAMSAPI.Application.Interfaces;

public interface IMenuService
{
    Task<ServiceResult<MenuResponseDto>> CreateMenuAsync(
        CreateMenuRequestDto request);

    Task<ServiceResult<List<MenuResponseDto>>> GetAllMenusAsync();

    Task<ServiceResult<MenuResponseDto>> GetMenuByIdAsync(long menuId);

    Task<ServiceResult<MenuResponseDto>> UpdateMenuAsync(
        long menuId,
        UpdateMenuRequestDto request);

    Task<ServiceResult<bool>> UpdateMenuStatusAsync(
        long menuId,
        bool isActive);
}
