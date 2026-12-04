using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories.VehicleMaster;

public class VehicleBrandRepository : IVehicleBrandRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleBrandRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<VehicleBrand> CreateAsync(VehicleBrand entity)
    {
        _context.VehicleBrands.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<VehicleBrand>> GetAllAsync(long tenantId)
    {
        return await _context.VehicleBrands
            .Where(b => (b.TenantId == tenantId || b.TenantId == 0) && b.Status != VehicleMasterStatus.Deleted)
            .OrderByDescending(b => b.TenantId == tenantId)
            .ThenBy(b => b.BrandName)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<VehicleBrand?> GetByIdAsync(long id, long tenantId)
    {
        return await _context.VehicleBrands
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.VehicleBrandId == id && (b.TenantId == tenantId || b.TenantId == 0) && b.Status != VehicleMasterStatus.Deleted);
    }

    public async Task<VehicleBrand> UpdateAsync(VehicleBrand entity)
    {
        _context.VehicleBrands.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var entity = await _context.VehicleBrands
            .FirstOrDefaultAsync(b => b.VehicleBrandId == id && (b.TenantId == tenantId || b.TenantId == 0) && b.Status != VehicleMasterStatus.Deleted);

        if (entity == null) return false;

        entity.Status = VehicleMasterStatus.Deleted;
        entity.IsDelete = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(string brandName, long tenantId, long? excludeId = null)
    {
        var query = _context.VehicleBrands
            .Where(b => b.BrandName.ToLower() == brandName.ToLower() &&
                        (b.TenantId == tenantId || b.TenantId == 0) &&
                        b.Status != VehicleMasterStatus.Deleted);

        if (excludeId.HasValue)
            query = query.Where(b => b.VehicleBrandId != excludeId.Value);

        return await query.AnyAsync();
    }

}
