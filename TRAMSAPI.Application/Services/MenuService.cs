using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Menu;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class MenuService : BaseService, IMenuService
{
    private readonly IMenuRepository _menuRepository;
    private readonly ICurrentUser _currentUser;

    public MenuService(
        IMenuRepository menuRepository,
        ICurrentUser currentUser,
        ILogger<MenuService> logger) : base(logger)
    {
        _menuRepository = menuRepository;
        _currentUser = currentUser;
    }

    public Task<ServiceResult<MenuResponseDto>> CreateMenuAsync(
        CreateMenuRequestDto request,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var menuKey = request.MenuKey.Trim();
            if (await _menuRepository.MenuKeyExistsAsync(menuKey))
            {
                return ServiceResult<MenuResponseDto>.Conflict("A menu with this key already exists.");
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
            return ServiceResult<MenuResponseDto>.Created(MapToResponse(menu), "Menu created successfully.");
        }, "creating menu");

    public Task<ServiceResult<PagedResultDto<MenuResponseDto>>> GetAllMenusAsync(
        PaginationFilterDto? filter = null,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var effectiveFilter = filter ?? new PaginationFilterDto();
            var menus = await _menuRepository.GetAllAsync();

            IEnumerable<MenuMaster> query = menus;
            if (effectiveFilter.NormalizedSearch is { } search)
            {
                query = query.Where(m =>
                    m.MenuName.ToLowerInvariant().Contains(search) ||
                    m.MenuKey.ToLowerInvariant().Contains(search));
            }

            var list = query.ToList();
            return ServiceResult<PagedResultDto<MenuResponseDto>>.Ok(
                ToPagedResult(list, effectiveFilter, MapToResponse));
        }, "retrieving menus");

    public Task<ServiceResult<MenuResponseDto>> GetMenuByIdAsync(
        long menuId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var menu = await _menuRepository.GetByIdAsync(menuId);
            if (menu == null)
            {
                return ServiceResult<MenuResponseDto>.NotFound("Menu not found.");
            }

            return ServiceResult<MenuResponseDto>.Ok(MapToResponse(menu));
        }, $"retrieving menu {menuId}");

    public Task<ServiceResult<MenuResponseDto>> UpdateMenuAsync(
        long menuId,
        UpdateMenuRequestDto request,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var menu = await _menuRepository.GetByIdAsync(menuId);
            if (menu == null)
            {
                return ServiceResult<MenuResponseDto>.NotFound("Menu not found.");
            }

            var menuKey = request.MenuKey.Trim();
            if (await _menuRepository.MenuKeyExistsAsync(menuKey, menuId))
            {
                return ServiceResult<MenuResponseDto>.Conflict("A menu with this key already exists.");
            }

            menu.MenuName = request.MenuName.Trim();
            menu.MenuKey = menuKey;

            await _menuRepository.UpdateAsync(menu);
            return ServiceResult<MenuResponseDto>.Ok(MapToResponse(menu), "Menu updated successfully.");
        }, $"updating menu {menuId}");

    public Task<ServiceResult<bool>> UpdateMenuStatusAsync(
        long menuId,
        bool isActive,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var menu = await _menuRepository.GetByIdAsync(menuId);
            if (menu == null)
            {
                return ServiceResult<bool>.NotFound("Menu not found.");
            }

            menu.IsActive = isActive;
            await _menuRepository.UpdateAsync(menu);

            return ServiceResult<bool>.Ok(
                true,
                isActive ? "Menu activated successfully." : "Menu deactivated successfully.");
        }, $"updating menu status {menuId}");

    public Task<ServiceResult<bool>> DeleteMenuAsync(
        long menuId,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            var menu = await _menuRepository.GetByIdAsync(menuId);
            if (menu == null)
            {
                return ServiceResult<bool>.NotFound("Menu not found.");
            }

            menu.IsDelete = true;
            await _menuRepository.UpdateAsync(menu);
            return ServiceResult<bool>.Ok(true, "Menu deleted successfully.");
        }, $"deleting menu {menuId}");

    private static MenuResponseDto MapToResponse(MenuMaster menu) => new()
    {
        MenuId = menu.MenuId,
        MenuName = menu.MenuName,
        MenuKey = menu.MenuKey,
        IsActive = menu.IsActive,
        CreatedAt = menu.CreatedAt
    };
}
