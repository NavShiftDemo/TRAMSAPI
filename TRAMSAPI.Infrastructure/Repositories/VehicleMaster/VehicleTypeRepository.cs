using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories.VehicleMaster;

public class VehicleTypeRepository : IVehicleTypeRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleTypeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<VehicleType> CreateAsync(VehicleType entity)
    {
        _context.VehicleTypes.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<VehicleType>> GetAllAsync(long tenantId)
    {
        return await _context.VehicleTypes
            .Include(t => t.Category)
            .Where(t => (t.TenantId == tenantId || t.TenantId == 0) && t.Status != VehicleMasterStatus.Deleted)
            .OrderByDescending(t => t.TenantId == tenantId)
            .ThenBy(t => t.TypeName)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<VehicleType?> GetByIdAsync(long id, long tenantId)
    {
        return await _context.VehicleTypes
            .Include(t => t.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.VehicleTypeId == id && (t.TenantId == tenantId || t.TenantId == 0) && t.Status != VehicleMasterStatus.Deleted);
    }

    public async Task<VehicleType> UpdateAsync(VehicleType entity)
    {
        _context.VehicleTypes.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var entity = await _context.VehicleTypes
            .FirstOrDefaultAsync(t => t.VehicleTypeId == id && (t.TenantId == tenantId || t.TenantId == 0) && t.Status != VehicleMasterStatus.Deleted);

        if (entity == null) return false;

        entity.Status = VehicleMasterStatus.Deleted;
        entity.IsDelete = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(string typeName, long tenantId, long? excludeId = null)
    {
        var query = _context.VehicleTypes
            .Where(t => t.TypeName.ToLower() == typeName.ToLower() &&
                        (t.TenantId == tenantId || t.TenantId == 0) &&
                        t.Status != VehicleMasterStatus.Deleted);

        if (excludeId.HasValue)
            query = query.Where(t => t.VehicleTypeId != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> CategoryExistsAsync(long categoryId, long tenantId)
    {
        return await _context.VehicleCategories
            .AnyAsync(c => c.VehicleCategoryId == categoryId &&
                           (c.TenantId == tenantId || c.TenantId == 0) &&
                           c.Status == VehicleMasterStatus.Active);
    }
}
