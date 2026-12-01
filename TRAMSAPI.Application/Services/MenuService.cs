
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Menu;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class MenuService : IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICurrentUser _currentUser;

    public MenuService(
        IMenuRepository menuRepository,
        ICurrentUser currentUser)
    {
        _menuRepository = menuRepository;
        _currentUser = currentUser;
    }

    public async Task<ServiceResult<MenuResponseDto>> CreateMenuAsync(
        CreateMenuRequestDto request)
    {
        string menuKey = request.MenuKey.Trim();

        if (await _menuRepository.MenuKeyExistsAsync(menuKey))
        {
            return ServiceResult<MenuResponseDto>.Fail(
                ServiceErrorType.Conflict,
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

        return ServiceResult<MenuResponseDto>.Ok(
            MapToResponse(menu),
            "Menu created successfully.");
    }

    public async Task<ServiceResult<List<MenuResponseDto>>> GetAllMenusAsync()
    {
        var menus = await _menuRepository.GetAllAsync();

        var response = menus.Select(MapToResponse).ToList();

        return ServiceResult<List<MenuResponseDto>>.Ok(
            response,
            "Menus retrieved successfully.");
    }

    public async Task<ServiceResult<MenuResponseDto>> GetMenuByIdAsync(
        long menuId)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        if (menu == null)
        {
            return ServiceResult<MenuResponseDto>.Fail(
                ServiceErrorType.NotFound,
                "Menu not found.");
        }

        return ServiceResult<MenuResponseDto>.Ok(
            MapToResponse(menu),
            "Menu retrieved successfully.");
    }

    public async Task<ServiceResult<MenuResponseDto>> UpdateMenuAsync(
        long menuId,
        UpdateMenuRequestDto request)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        if (menu == null)
        {
            return ServiceResult<MenuResponseDto>.Fail(
                ServiceErrorType.NotFound,
                "Menu not found.");
        }

        string menuKey = request.MenuKey.Trim();

        if (await _menuRepository.MenuKeyExistsAsync(menuKey, menuId))
        {
            return ServiceResult<MenuResponseDto>.Fail(
                ServiceErrorType.Conflict,
                "A menu with this key already exists.");
        }

        menu.MenuName = request.MenuName.Trim();
        menu.MenuKey = menuKey;

        await _menuRepository.UpdateAsync(menu);

        return ServiceResult<MenuResponseDto>.Ok(
            MapToResponse(menu),
            "Menu updated successfully.");
    }

    public async Task<ServiceResult<bool>> UpdateMenuStatusAsync(
        long menuId,
        bool isActive)
    {
        var menu = await _menuRepository.GetByIdAsync(menuId);

        if (menu == null)
        {
            return ServiceResult<bool>.Fail(
                ServiceErrorType.NotFound,
                "Menu not found.");
        }

        menu.IsActive = isActive;

        await _menuRepository.UpdateAsync(menu);

        return ServiceResult<bool>.Ok(
            true,
            isActive
                ? "Menu activated successfully."
                : "Menu deactivated successfully.");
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
