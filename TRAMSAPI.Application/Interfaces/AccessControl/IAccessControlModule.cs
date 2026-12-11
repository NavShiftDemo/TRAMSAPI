using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IAccessControlRepository
{
    // Actions
    Task<(IReadOnlyList<ActionMaster> Items, int TotalCount)> GetPagedActionsAsync(PaginationFilterDto filter, CancellationToken ct = default);
    Task<ActionMaster?> GetActionByIdAsync(long actionId, CancellationToken ct = default);
    Task<IReadOnlyList<ActionMaster>> GetActionsByIdsAsync(IReadOnlyList<long> actionIds, CancellationToken ct = default);
    Task<bool> ActionNameExistsAsync(string name, long? excludeId = null, CancellationToken ct = default);
    Task<ActionMaster> AddActionAsync(ActionMaster entity, CancellationToken ct = default);
    Task UpdateActionAsync(ActionMaster entity, CancellationToken ct = default);

    // MenuActionMappings
    Task<(IReadOnlyList<MenuActionMapping> Items, int TotalCount)> GetPagedMenuActionsAsync(long? menuId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<IReadOnlyList<MenuActionMapping>> GetActiveMenuActionsAsync(CancellationToken ct = default);
    Task<MenuActionMapping?> GetMenuActionByIdAsync(long id, CancellationToken ct = default);
    Task<bool> MenuActionExistsAsync(long menuId, long actionId, CancellationToken ct = default);
    Task<bool> MenuExistsAsync(long menuId, CancellationToken ct = default);
    Task<bool> IsMenuSystemAsync(long menuId, CancellationToken ct = default);
    Task<MenuActionMapping> AddMenuActionAsync(MenuActionMapping entity, CancellationToken ct = default);
    Task<IReadOnlyList<MenuActionMapping>> AssignMenuActionsAsync(long menuId, IReadOnlyList<long> actionIds, bool isActive, long actorUserId, CancellationToken ct = default);
    Task<IReadOnlyList<MenuActionMapping>> SyncMenuActionsAsync(long menuId, IReadOnlyList<long> actionIds, bool isActive, long actorUserId, CancellationToken ct = default);
    Task UpdateMenuActionAsync(MenuActionMapping entity, CancellationToken ct = default);

    // AccessPermissionMappings
    Task<(IReadOnlyList<AccessPermissionMapping> Items, int TotalCount)> GetPagedPermissionsAsync(long tenantId, AccessPermissionFilterDto filter, CancellationToken ct = default);
    Task<AccessPermissionMapping?> GetPermissionByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<bool> PermissionExistsAsync(long tenantId, long? roleId, long? userId, long? menuId, long actionId, CancellationToken ct = default);
    Task<AccessPermissionMapping> AddPermissionAsync(AccessPermissionMapping entity, CancellationToken ct = default);
    Task UpdatePermissionAsync(AccessPermissionMapping entity, CancellationToken ct = default);
    Task<IReadOnlyList<AccessPermissionMapping>> GetCallerActivePermissionsAsync(long tenantId, long userId, CancellationToken ct = default);
    Task<bool> UserHasSystemRoleAsync(long userId, CancellationToken ct = default);
    Task<Role?> GetRoleForPermissionTargetAsync(long tenantId, long roleId, CancellationToken ct = default);
    Task<IReadOnlyList<long>> GetAffectedUserIdsAsync(long tenantId, long? roleId, long? userId, CancellationToken ct = default);
    Task SyncPermissionsAsync(
        long tenantId,
        long? roleId,
        long? userId,
        IReadOnlyList<PermissionMenuActionItemDto>? menuPermissions,
        IReadOnlyList<long> actionIds,
        long actorUserId,
        IReadOnlySet<(long MenuId, long ActionId)>? callerPermittedPairs = null,
        IReadOnlySet<long>? callerGlobalActionIds = null,
        CancellationToken ct = default);
}

public interface IActionService
{
    Task<ServiceResult<PagedResultDto<ActionMasterDto>>> GetAllAsync(PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<ActionMasterDto>> GetByIdAsync(long id, CancellationToken ct = default);
    Task<ServiceResult<ActionMasterDto>> CreateAsync(long actorUserId, CreateActionRequest request, CancellationToken ct = default);
    Task<ServiceResult<ActionMasterDto>> UpdateAsync(long id, UpdateActionRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long id, CancellationToken ct = default);
}

public interface IMenuActionService
{
    Task<ServiceResult<PagedResultDto<MenuActionMappingDto>>> GetAllAsync(long? menuId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<MenuActionMappingDto>> CreateAsync(long actorUserId, CreateMenuActionRequest request, CancellationToken ct = default);
    Task<ServiceResult<List<MenuActionMappingDto>>> SyncAsync(long actorUserId, SyncMenuActionsRequest request, CancellationToken ct = default);
    Task<ServiceResult<MenuActionMappingDto>> UpdateAsync(long id, long actorUserId, UpdateMenuActionRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> ToggleStatusAsync(long id, bool isActive, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long id, CancellationToken ct = default);
}

public interface IAccessPermissionService
{
    Task<ServiceResult<PagedResultDto<AccessPermissionDto>>> GetAllAsync(long tenantId, AccessPermissionFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<List<PermissionMatrixMenuDto>>> GetMatrixAsync(long tenantId, long actorUserId, long? targetRoleId = null, CancellationToken ct = default);
    Task<ServiceResult<AccessPermissionDto>> CreateAsync(long tenantId, long actorUserId, CreateAccessPermissionRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> SyncAsync(long tenantId, long actorUserId, SyncPermissionsRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> ToggleStatusAsync(long tenantId, long id, bool isActive, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}
