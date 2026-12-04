using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class AccessControlRepository : IAccessControlRepository
{
    private readonly ApplicationDbContext _context;

    public AccessControlRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // ── Actions ───────────────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<ActionMaster> Items, int TotalCount)> GetPagedActionsAsync(
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.ActionMasters.AsNoTracking().AsQueryable();

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(a =>
                a.ActionName.ToLower().Contains(s) ||
                (a.Description != null && a.Description.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(a => a.ActionName)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<ActionMaster?> GetActionByIdAsync(long actionId, CancellationToken ct = default) =>
        _context.ActionMasters.FirstOrDefaultAsync(a => a.ActionId == actionId, ct);

    public Task<bool> ActionNameExistsAsync(string name, long? excludeId = null, CancellationToken ct = default)
    {
        var norm = name.Trim().ToLowerInvariant();
        return _context.ActionMasters.AnyAsync(a =>
            a.ActionName.ToLower() == norm &&
            (!excludeId.HasValue || a.ActionId != excludeId.Value), ct);
    }

    public async Task<ActionMaster> AddActionAsync(ActionMaster entity, CancellationToken ct = default)
    {
        await _context.ActionMasters.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateActionAsync(ActionMaster entity, CancellationToken ct = default)
    {
        _context.ActionMasters.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── MenuActionMappings ────────────────────────────────────────────────────
    public async Task<(IReadOnlyList<MenuActionMapping> Items, int TotalCount)> GetPagedMenuActionsAsync(
        long? menuId,
        PaginationFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.MenuActionMappings
            .AsNoTracking()
            .Include(m => m.Menu)
            .Include(m => m.Action)
            .AsQueryable();

        if (menuId.HasValue)
            query = query.Where(m => m.MenuId == menuId.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(m =>
                (m.Menu != null && (m.Menu.MenuName.ToLower().Contains(s) || m.Menu.MenuKey.ToLower().Contains(s))) ||
                (m.Action != null && m.Action.ActionName.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(m => m.MenuId)
            .ThenBy(m => m.ActionId)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<MenuActionMapping?> GetMenuActionByIdAsync(long id, CancellationToken ct = default) =>
        _context.MenuActionMappings
            .Include(m => m.Menu)
            .Include(m => m.Action)
            .FirstOrDefaultAsync(m => m.MenuActionMappingId == id, ct);

    public Task<bool> MenuActionExistsAsync(long menuId, long actionId, CancellationToken ct = default) =>
        _context.MenuActionMappings.AnyAsync(m => m.MenuId == menuId && m.ActionId == actionId, ct);

    public Task<bool> MenuExistsAsync(long menuId, CancellationToken ct = default) =>
        _context.MenuMasters.AnyAsync(m => m.MenuId == menuId, ct);

    public async Task<MenuActionMapping> AddMenuActionAsync(MenuActionMapping entity, CancellationToken ct = default)
    {
        await _context.MenuActionMappings.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetMenuActionByIdAsync(entity.MenuActionMappingId, ct))!;
    }

    public async Task UpdateMenuActionAsync(MenuActionMapping entity, CancellationToken ct = default)
    {
        _context.MenuActionMappings.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    // ── AccessPermissionMappings ──────────────────────────────────────────────
    public async Task<(IReadOnlyList<AccessPermissionMapping> Items, int TotalCount)> GetPagedPermissionsAsync(
        long tenantId,
        AccessPermissionFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.AccessPermissionMappings
            .AsNoTracking()
            .Include(p => p.Role)
            .Include(p => p.User)
            .Include(p => p.Action)
            .Where(p => p.TenantId == tenantId);

        if (filter.RoleId.HasValue)
            query = query.Where(p => p.RoleId == filter.RoleId.Value);

        if (filter.UserId.HasValue)
            query = query.Where(p => p.UserId == filter.UserId.Value);

        if (filter.ActionId.HasValue)
            query = query.Where(p => p.ActionId == filter.ActionId.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(p =>
                (p.Role != null && p.Role.RoleName.ToLower().Contains(s)) ||
                (p.User != null && p.User.Name.ToLower().Contains(s)) ||
                (p.Action != null && p.Action.ActionName.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<AccessPermissionMapping?> GetPermissionByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.AccessPermissionMappings
            .Include(p => p.Role)
            .Include(p => p.User)
            .Include(p => p.Action)
            .FirstOrDefaultAsync(p => p.TenantId == tenantId && p.AccessPermissionId == id, ct);

    public Task<bool> PermissionExistsAsync(long tenantId, long? roleId, long? userId, long actionId, CancellationToken ct = default) =>
        _context.AccessPermissionMappings.AnyAsync(p =>
            p.TenantId == tenantId &&
            p.RoleId == roleId &&
            p.UserId == userId &&
            p.ActionId == actionId, ct);

    public async Task<AccessPermissionMapping> AddPermissionAsync(AccessPermissionMapping entity, CancellationToken ct = default)
    {
        await _context.AccessPermissionMappings.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return (await GetPermissionByIdAsync(entity.TenantId, entity.AccessPermissionId, ct))!;
    }

    public async Task UpdatePermissionAsync(AccessPermissionMapping entity, CancellationToken ct = default)
    {
        _context.AccessPermissionMappings.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task SyncPermissionsAsync(
        long tenantId,
        long? roleId,
        long? userId,
        IReadOnlyList<long> actionIds,
        long actorUserId,
        CancellationToken ct = default)
    {
        var existing = await _context.AccessPermissionMappings
            .Where(p => p.TenantId == tenantId && p.RoleId == roleId && p.UserId == userId)
            .ToListAsync(ct);

        var desiredSet = actionIds.Distinct().ToHashSet();

        foreach (var item in existing)
        {
            if (!desiredSet.Contains(item.ActionId))
                item.IsDelete = true;
            else
                item.IsActive = true;
        }

        var existingActionIds = existing.Select(p => p.ActionId).ToHashSet();
        var toAdd = desiredSet.Where(id => !existingActionIds.Contains(id)).ToList();

        if (toAdd.Count > 0)
        {
            var validActionIds = await _context.ActionMasters
                .Where(a => toAdd.Contains(a.ActionId))
                .Select(a => a.ActionId)
                .ToListAsync(ct);

            var now = DateTime.UtcNow;
            foreach (var actionId in validActionIds)
            {
                await _context.AccessPermissionMappings.AddAsync(new AccessPermissionMapping
                {
                    TenantId = tenantId,
                    RoleId = roleId,
                    UserId = userId,
                    ActionId = actionId,
                    IsActive = true,
                    CreatedAt = now,
                    CreatedBy = actorUserId
                }, ct);
            }
        }

        await _context.SaveChangesAsync(ct);
    }
}
