using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleCategoryRepository
{
    Task<VehicleCategory> CreateAsync(VehicleCategory entity);
    Task<IEnumerable<VehicleCategory>> GetAllAsync(long tenantId);
    Task<VehicleCategory?> GetByIdAsync(long id, long tenantId);
    Task<VehicleCategory> UpdateAsync(VehicleCategory entity);
    Task<bool> DeleteAsync(long id, long tenantId);
    Task<bool> ExistsAsync(string categoryName, long tenantId, long? excludeId = null);
}
