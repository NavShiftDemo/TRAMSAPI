using Microsoft.EntityFrameworkCore;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;
using TRAMSAPI.Infrastructure.Persistence;

namespace TRAMSAPI.Infrastructure.Repositories.VehicleMaster;

public class VehicleRepository : IVehicleRepository
{
    private readonly ApplicationDbContext _context;

    public VehicleRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle> CreateAsync(Vehicle entity)
    {
        _context.Vehicles.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync(long tenantId)
    {
        return await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Brand)
            .Include(v => v.FuelType)
            .Where(v => v.TenantId == tenantId)
            .OrderBy(v => v.VehicleNumber)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Vehicle?> GetByIdAsync(long id, long tenantId)
    {
        return await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Brand)
            .Include(v => v.FuelType)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.VehicleId == id && v.TenantId == tenantId);
    }

    public async Task<Vehicle> UpdateAsync(Vehicle entity)
    {
        _context.Vehicles.Update(entity);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        return await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Brand)
            .Include(v => v.FuelType)
            .AsNoTracking()
            .FirstAsync(v => v.VehicleId == entity.VehicleId);
    }

    public async Task<bool> DeleteAsync(long id, long tenantId)
    {
        var entity = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.VehicleId == id && v.TenantId == tenantId);

        if (entity == null) return false;

        entity.IsDelete = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> VehicleNumberExistsAsync(string vehicleNumber, long tenantId, long? excludeId = null)
    {
        var query = _context.Vehicles
            .Where(v => v.VehicleNumber.ToUpper() == vehicleNumber.ToUpper() && v.TenantId == tenantId);

        if (excludeId.HasValue)
            query = query.Where(v => v.VehicleId != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<bool> VehicleTypeExistsAsync(long vehicleTypeId, long tenantId)
    {
        return await _context.VehicleTypes
            .AnyAsync(t => t.VehicleTypeId == vehicleTypeId &&
                           (t.TenantId == tenantId || t.TenantId == 0) &&
                           t.Status == VehicleMasterStatus.Active);
    }

    public async Task<bool> VehicleBrandExistsAsync(long vehicleBrandId, long tenantId)
    {
        return await _context.VehicleBrands
            .AnyAsync(b => b.VehicleBrandId == vehicleBrandId &&
                           (b.TenantId == tenantId || b.TenantId == 0) &&
                           b.Status == VehicleMasterStatus.Active);
    }

    public async Task<bool> FuelTypeExistsAsync(long fuelTypeId, long tenantId)
    {
        return await _context.FuelTypes
            .AnyAsync(f => f.FuelTypeId == fuelTypeId &&
                           (f.TenantId == tenantId || f.TenantId == 0) &&
                           f.Status == VehicleMasterStatus.Active);
    }
}
