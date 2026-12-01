using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleBrandRepository
{
    Task<VehicleBrand> CreateAsync(VehicleBrand entity);
    Task<IEnumerable<VehicleBrand>> GetAllAsync(long tenantId);
    Task<VehicleBrand?> GetByIdAsync(long id, long tenantId);
    Task<VehicleBrand> UpdateAsync(VehicleBrand entity);
    Task<bool> DeleteAsync(long id, long tenantId);
    Task<bool> ExistsAsync(string brandName, long tenantId, long? excludeId = null);
}
