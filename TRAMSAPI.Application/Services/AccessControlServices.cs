using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class ActionService : BaseService, IActionService
{
    private readonly IAccessControlRepository _repo;

    public ActionService(IAccessControlRepository repo, ILogger<ActionService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<ActionMasterDto>>> GetAllAsync(PaginationFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedActionsAsync(filter, ct);
            return ServiceResult<PagedResultDto<ActionMasterDto>>.Ok(
                PagedResultDto<ActionMasterDto>.Create(items.Select(MapAction).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving actions");

    public Task<ServiceResult<ActionMasterDto>> GetByIdAsync(long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var action = await _repo.GetActionByIdAsync(id, ct);
            return action == null
                ? ServiceResult<ActionMasterDto>.NotFound($"Action {id} not found.")
                : ServiceResult<ActionMasterDto>.Ok(MapAction(action));
        }, $"retrieving action {id}");

    public Task<ServiceResult<ActionMasterDto>> CreateAsync(long actorUserId, CreateActionRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var name = request.ActionName.Trim();
            if (await _repo.ActionNameExistsAsync(name, ct: ct))
                return ServiceResult<ActionMasterDto>.Conflict($"Action '{name}' already exists.");

            var entity = new ActionMaster
            {
                ActionName = name,
                Description = NormalizeOptional(request.Description),
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddActionAsync(entity, ct);
            return ServiceResult<ActionMasterDto>.Created(MapAction(created), "Action created successfully.");
        }, "creating action");

    public Task<ServiceResult<ActionMasterDto>> UpdateAsync(long id, UpdateActionRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetActionByIdAsync(id, ct);
            if (entity == null)
                return ServiceResult<ActionMasterDto>.NotFound($"Action {id} not found.");

            var name = request.ActionName.Trim();
            if (await _repo.ActionNameExistsAsync(name, excludeId: id, ct: ct))
                return ServiceResult<ActionMasterDto>.Conflict($"Action '{name}' already exists.");

            entity.ActionName = name;
            entity.Description = NormalizeOptional(request.Description);
            entity.IsActive = request.IsActive;

            await _repo.UpdateActionAsync(entity, ct);
            return ServiceResult<ActionMasterDto>.Ok(MapAction(entity), "Action updated successfully.");
        }, $"updating action {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetActionByIdAsync(id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Action {id} not found.");

            entity.IsDelete = true;
            entity.IsActive = false;
            await _repo.UpdateActionAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Action deleted successfully.");
        }, $"deleting action {id}");

    private static ActionMasterDto MapAction(ActionMaster a) => new()
    {
        ActionId = a.ActionId,
        ActionName = a.ActionName,
        Description = a.Description,
        IsActive = a.IsActive,
        CreatedAt = a.CreatedAt
    };
}

public class MenuActionService : BaseService, IMenuActionService
{
    private readonly IAccessControlRepository _repo;

    public MenuActionService(IAccessControlRepository repo, ILogger<MenuActionService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<MenuActionMappingDto>>> GetAllAsync(long? menuId, PaginationFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedMenuActionsAsync(menuId, filter, ct);
            return ServiceResult<PagedResultDto<MenuActionMappingDto>>.Ok(
                PagedResultDto<MenuActionMappingDto>.Create(items.Select(MapMenuAction).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving menu-action mappings");

    public Task<ServiceResult<MenuActionMappingDto>> CreateAsync(long actorUserId, CreateMenuActionRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!await _repo.MenuExistsAsync(request.MenuId, ct))
                return ServiceResult<MenuActionMappingDto>.NotFound($"Menu {request.MenuId} not found.");

            if (await _repo.GetActionByIdAsync(request.ActionId, ct) == null)
                return ServiceResult<MenuActionMappingDto>.NotFound($"Action {request.ActionId} not found.");

            if (await _repo.MenuActionExistsAsync(request.MenuId, request.ActionId, ct))
                return ServiceResult<MenuActionMappingDto>.Conflict("This menu action mapping already exists.");

            var entity = new MenuActionMapping
            {
                MenuId = request.MenuId,
                ActionId = request.ActionId,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddMenuActionAsync(entity, ct);
            return ServiceResult<MenuActionMappingDto>.Created(MapMenuAction(created), "Menu action mapped successfully.");
        }, "creating menu action mapping");

    public Task<ServiceResult<bool>> ToggleStatusAsync(long id, bool isActive, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetMenuActionByIdAsync(id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Menu action mapping {id} not found.");

            entity.IsActive = isActive;
            await _repo.UpdateMenuActionAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Menu action status updated.");
        }, $"toggling menu action mapping {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetMenuActionByIdAsync(id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Menu action mapping {id} not found.");

            entity.IsDelete = true;
            entity.IsActive = false;
            await _repo.UpdateMenuActionAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Menu action mapping deleted.");
        }, $"deleting menu action mapping {id}");

    private static MenuActionMappingDto MapMenuAction(MenuActionMapping m) => new()
    {
        MenuActionMappingId = m.MenuActionMappingId,
        MenuId = m.MenuId,
        MenuName = m.Menu?.MenuName,
        MenuKey = m.Menu?.MenuKey,
        ActionId = m.ActionId,
        ActionName = m.Action?.ActionName,
        IsActive = m.IsActive,
        CreatedAt = m.CreatedAt
    };
}

public class AccessPermissionService : BaseService, IAccessPermissionService
{
    private readonly IAccessControlRepository _repo;

    public AccessPermissionService(IAccessControlRepository repo, ILogger<AccessPermissionService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<AccessPermissionDto>>> GetAllAsync(
        long tenantId,
        AccessPermissionFilterDto filter,
        CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedPermissionsAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<AccessPermissionDto>>.Ok(
                PagedResultDto<AccessPermissionDto>.Create(items.Select(MapPerm).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving access permissions");

    public Task<ServiceResult<AccessPermissionDto>> CreateAsync(
        long tenantId,
        long actorUserId,
        CreateAccessPermissionRequest request,
        CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!request.RoleId.HasValue && !request.UserId.HasValue)
                return ServiceResult<AccessPermissionDto>.BadRequest("Either RoleId or UserId must be specified.");

            if (await _repo.GetActionByIdAsync(request.ActionId, ct) == null)
                return ServiceResult<AccessPermissionDto>.NotFound($"Action {request.ActionId} not found.");

            if (await _repo.PermissionExistsAsync(tenantId, request.RoleId, request.UserId, request.ActionId, ct))
                return ServiceResult<AccessPermissionDto>.Conflict("This permission mapping already exists.");

            var entity = new AccessPermissionMapping
            {
                TenantId = tenantId,
                RoleId = request.RoleId,
                UserId = request.UserId,
                ActionId = request.ActionId,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddPermissionAsync(entity, ct);
            return ServiceResult<AccessPermissionDto>.Created(MapPerm(created), "Permission granted successfully.");
        }, "creating access permission");

    public Task<ServiceResult<bool>> SyncAsync(
        long tenantId,
        long actorUserId,
        SyncPermissionsRequest request,
        CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (!request.RoleId.HasValue && !request.UserId.HasValue)
                return ServiceResult<bool>.BadRequest("Either RoleId or UserId must be specified.");

            await _repo.SyncPermissionsAsync(tenantId, request.RoleId, request.UserId, request.ActionIds, actorUserId, ct);
            return ServiceResult<bool>.Ok(true, "Permissions synchronized successfully.");
        }, "synchronizing access permissions");

    public Task<ServiceResult<bool>> ToggleStatusAsync(long tenantId, long id, bool isActive, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetPermissionByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Permission mapping {id} not found.");

            entity.IsActive = isActive;
            await _repo.UpdatePermissionAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Permission status updated.");
        }, $"toggling permission {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetPermissionByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Permission mapping {id} not found.");

            entity.IsDelete = true;
            entity.IsActive = false;
            await _repo.UpdatePermissionAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Permission mapping deleted.");
        }, $"deleting permission {id}");

    private static AccessPermissionDto MapPerm(AccessPermissionMapping p) => new()
    {
        AccessPermissionId = p.AccessPermissionId,
        TenantId = p.TenantId,
        RoleId = p.RoleId,
        RoleName = p.Role?.RoleName,
        UserId = p.UserId,
        UserName = p.User?.Name,
        ActionId = p.ActionId,
        ActionName = p.Action?.ActionName,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt
    };
}
