
using TRAMSAPI.Application.DTOs.Menu;

namespace TRAMSAPI.Application.Interfaces;

public interface IMenuService
{
    Task<MenuResponseDto> CreateMenuAsync(CreateMenuRequestDto request);

    Task<List<MenuResponseDto>> GetAllMenusAsync();

    Task<MenuResponseDto?> GetMenuByIdAsync(long menuId);

    Task<MenuResponseDto?> UpdateMenuAsync(
        long menuId,
        UpdateMenuRequestDto request);

    Task<bool> UpdateMenuStatusAsync(long menuId, bool isActive);
}
