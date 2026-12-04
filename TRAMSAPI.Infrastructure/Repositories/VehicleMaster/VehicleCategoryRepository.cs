using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories.VehicleMaster;

public class VehicleCategoryRepository : IVehicleCategoryRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleCategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<VehicleCategory> CreateAsync(VehicleCategory entity)
    {
        _context.VehicleCategories.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<VehicleCategory>> GetAllAsync(long tenantId)
    {
        return await _context.VehicleCategories
            .Where(c => (c.TenantId == tenantId || c.TenantId == 0) && c.Status != VehicleMasterStatus.Deleted)
            .OrderByDescending(c => c.TenantId == tenantId)
            .ThenBy(c => c.CategoryName)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<VehicleCategory?> GetByIdAsync(long id, long tenantId)
    {
        return await _context.VehicleCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.VehicleCategoryId == id && (c.TenantId == tenantId || c.TenantId == 0) && c.Status != VehicleMasterStatus.Deleted);
    }

    public async Task<VehicleCategory> UpdateAsync(VehicleCategory entity)
    {
        _context.VehicleCategories.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var entity = await _context.VehicleCategories
            .FirstOrDefaultAsync(c => c.VehicleCategoryId == id && (c.TenantId == tenantId || c.TenantId == 0) && c.Status != VehicleMasterStatus.Deleted);

        if (entity == null) return false;

        entity.Status = VehicleMasterStatus.Deleted;
        entity.IsDelete = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(string categoryName, long tenantId, long? excludeId = null)
    {
        var query = _context.VehicleCategories
            .Where(c => c.CategoryName.ToLower() == categoryName.ToLower() &&
                        (c.TenantId == tenantId || c.TenantId == 0) &&
                        c.Status != VehicleMasterStatus.Deleted);

        if (excludeId.HasValue)
            query = query.Where(c => c.VehicleCategoryId != excludeId.Value);

        return await query.AnyAsync();
    }

}
