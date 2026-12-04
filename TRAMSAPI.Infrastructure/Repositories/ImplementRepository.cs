using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Implements;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories;

public class ImplementRepository : IImplementRepository
{
    private readonly ApplicationDbContext _context;

    public ImplementRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<ImplementationMaster> Items, int TotalCount)> GetPagedMastersAsync(
        long tenantId,
        PaginationFilterDto filter,
        long? vehicleCategoryId = null,
        bool? isActive = null,
        CancellationToken ct = default)
    {
        var query = _context.ImplementationMasters
            .AsNoTracking()
            .Where(m => m.TenantId == tenantId || m.TenantId == 0);

        if (vehicleCategoryId.HasValue)
            query = query.Where(m => m.VehicleCategoryId == vehicleCategoryId.Value);

        if (isActive.HasValue)
            query = query.Where(m => m.IsActive == isActive.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(m =>
                m.ImplementationName.ToLower().Contains(s) ||
                (m.Description != null && m.Description.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(m => m.TenantId == tenantId)
            .ThenBy(m => m.ImplementationName)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<ImplementationMaster?> GetMasterByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.ImplementationMasters.FirstOrDefaultAsync(m => (m.TenantId == tenantId || m.TenantId == 0) && m.ImplementationMasterId == id, ct);

    public Task<bool> MasterNameExistsAsync(long tenantId, string name, long? excludeId = null, CancellationToken ct = default)
    {
        var norm = name.Trim().ToLowerInvariant();
        return _context.ImplementationMasters.AnyAsync(m =>
            (m.TenantId == tenantId || m.TenantId == 0) &&
            m.ImplementationName.ToLower() == norm &&
            (!excludeId.HasValue || m.ImplementationMasterId != excludeId.Value), ct);
    }

    public Task<bool> CategoryExistsAsync(long tenantId, long categoryId, CancellationToken ct = default) =>
        _context.VehicleCategories.AnyAsync(c => (c.TenantId == tenantId || c.TenantId == 0) && c.VehicleCategoryId == categoryId, ct);

    public async Task<Dictionary<long, string>> GetCategoryNamesAsync(long tenantId, CancellationToken ct = default) =>
        await _context.VehicleCategories
            .AsNoTracking()
            .Where(c => c.TenantId == tenantId || c.TenantId == 0)
            .ToDictionaryAsync(c => c.VehicleCategoryId, c => c.CategoryName, ct);

    public async Task<ImplementationMaster> AddMasterAsync(ImplementationMaster entity, CancellationToken ct = default)
    {
        await _context.ImplementationMasters.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateMasterAsync(ImplementationMaster entity, CancellationToken ct = default)
    {
        _context.ImplementationMasters.Update(entity);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<(IReadOnlyList<ImplementAsset> Items, int TotalCount)> GetPagedAssetsAsync(
        long tenantId,
        ImplementAssetFilterDto filter,
        CancellationToken ct = default)
    {
        var query = _context.ImplementAssets
            .AsNoTracking()
            .Where(a => a.TenantId == tenantId);

        if (filter.ImplementMasterId.HasValue)
            query = query.Where(a => a.ImplementMasterId == filter.ImplementMasterId.Value);

        if (filter.Status.HasValue)
            query = query.Where(a => a.Status == filter.Status.Value);

        if (filter.OwnershipType.HasValue)
            query = query.Where(a => a.OwnershipType == filter.OwnershipType.Value);

        if (filter.NormalizedSearch is { } s)
        {
            query = query.Where(a =>
                a.ImplementCode.ToLower().Contains(s) ||
                (a.Name != null && a.Name.ToLower().Contains(s)) ||
                (a.Description != null && a.Description.ToLower().Contains(s)));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenBy(a => a.ImplementCode)
            .Skip((filter.NormalizedPageNumber - 1) * filter.NormalizedPageSize)
            .Take(filter.NormalizedPageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public Task<ImplementAsset?> GetAssetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        _context.ImplementAssets.FirstOrDefaultAsync(a => a.TenantId == tenantId && a.ImplementAssetId == id, ct);

    public Task<bool> AssetCodeExistsAsync(long tenantId, string code, long? excludeId = null, CancellationToken ct = default)
    {
        var norm = code.Trim().ToUpperInvariant();
        return _context.ImplementAssets.AnyAsync(a =>
            a.TenantId == tenantId &&
            a.ImplementCode.ToUpper() == norm &&
            (!excludeId.HasValue || a.ImplementAssetId != excludeId.Value), ct);
    }

    public async Task<Dictionary<long, string>> GetMasterNamesAsync(long tenantId, CancellationToken ct = default) =>
        await _context.ImplementationMasters
            .AsNoTracking()
            .Where(m => m.TenantId == tenantId || m.TenantId == 0)
            .ToDictionaryAsync(m => m.ImplementationMasterId, m => m.ImplementationName, ct);

    public async Task<ImplementAsset> AddAssetAsync(ImplementAsset entity, CancellationToken ct = default)
    {
        await _context.ImplementAssets.AddAsync(entity, ct);
        await _context.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAssetAsync(ImplementAsset entity, CancellationToken ct = default)
    {
        _context.ImplementAssets.Update(entity);
        await _context.SaveChangesAsync(ct);
    }
}
