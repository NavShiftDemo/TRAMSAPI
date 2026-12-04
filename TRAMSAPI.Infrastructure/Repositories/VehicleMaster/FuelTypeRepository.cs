using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories.VehicleMaster;

public class FuelTypeRepository : IFuelTypeRepository
{
    private readonly ApplicationDbContext _context;

    public FuelTypeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FuelType> CreateAsync(FuelType entity)
    {
        _context.FuelTypes.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<FuelType>> GetAllAsync(long tenantId)
    {
        return await _context.FuelTypes
            .Where(f => (f.TenantId == tenantId || f.TenantId == 0) && f.Status != VehicleMasterStatus.Deleted)
            .OrderByDescending(f => f.TenantId == tenantId)
            .ThenBy(f => f.FuelName)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<FuelType?> GetByIdAsync(long id, long tenantId)
    {
        return await _context.FuelTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.FuelTypeId == id && (f.TenantId == tenantId || f.TenantId == 0) && f.Status != VehicleMasterStatus.Deleted);
    }

    public async Task<FuelType> UpdateAsync(FuelType entity)
    {
        _context.FuelTypes.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var entity = await _context.FuelTypes
            .FirstOrDefaultAsync(f => f.FuelTypeId == id && (f.TenantId == tenantId || f.TenantId == 0) && f.Status != VehicleMasterStatus.Deleted);

        if (entity == null) return false;

        entity.Status = VehicleMasterStatus.Deleted;
        entity.IsDelete = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(string fuelName, long tenantId, long? excludeId = null)
    {
        var query = _context.FuelTypes
            .Where(f => f.FuelName.ToLower() == fuelName.ToLower() &&
                        (f.TenantId == tenantId || f.TenantId == 0) &&
                        f.Status != VehicleMasterStatus.Deleted);

        if (excludeId.HasValue)
            query = query.Where(f => f.FuelTypeId != excludeId.Value);

        return await query.AnyAsync();
    }

}
