
using TRAMSAPI.Application.DTOs.Menu;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICurrentUser _currentUser;

    public MenuService(IMenuRepository menuRepository, ICurrentUser currentUser)
    {
        _menuRepository = menuRepository;
        _currentUser = currentUser;
    }

    public async Task<MenuResponseDto> CreateMenuAsync(
        CreateMenuRequestDto request)
    {
        string menuKey = request.MenuKey.Trim();

        if (await _menuRepository.MenuKeyExistsAsync(menuKey))
        {
            throw new InvalidOperationException(
                "A menu with this key already exists.");
        }

        var menu = new MenuMaster
        {
            MenuName = request.MenuName.Trim(),
            MenuKey = menuKey,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        await _menuRepository.AddAsync(menu);

        return MapToResponse(menu);
    }

    public async Task<List<MenuResponseDto>> GetAllMenusAsync()
    {
        var menus = await _menuRepository.GetAllAsync();

        return menus.Select(MapToResponse).ToList();
    }

    public async Task<MenuResponseDto?> GetMenuByIdAsync(long menuId)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        return menu == null ? null : MapToResponse(menu);
    }

    public async Task<MenuResponseDto?> UpdateMenuAsync(
        long menuId,
        UpdateMenuRequestDto request)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        if (menu == null)
        {
            return null;
        }

        string menuKey = request.MenuKey.Trim();

        if (await _menuRepository.MenuKeyExistsAsync(menuKey, menuId))
        {
            throw new InvalidOperationException(
                "A menu with this key already exists.");
        }

        menu.MenuName = request.MenuName.Trim();
        menu.MenuKey = menuKey;

        await _menuRepository.UpdateAsync(menu);

        return MapToResponse(menu);
    }

    public async Task<bool> UpdateMenuStatusAsync(
        long menuId,
        bool isActive)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        if (menu == null)
        {
            return false;
        }

        menu.IsActive = isActive;

        await _menuRepository.UpdateAsync(menu);

        return true;
    }

    private static MenuResponseDto MapToResponse(MenuMaster menu)
    {
        return new MenuResponseDto
        {
            MenuId = menu.MenuId,
            MenuName = menu.MenuName,
            MenuKey = menu.MenuKey,
            IsActive = menu.IsActive,
            CreatedAt = menu.CreatedAt
        };
    }
}
