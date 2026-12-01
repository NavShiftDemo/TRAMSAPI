using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleTypeRepository
{
    Task<VehicleType> CreateAsync(VehicleType entity);
    Task<IEnumerable<VehicleType>> GetAllAsync(long tenantId);
    Task<VehicleType?> GetByIdAsync(long id, long tenantId);
    Task<VehicleType> UpdateAsync(VehicleType entity);
    Task<bool> DeleteAsync(long id, long tenantId);
    Task<bool> ExistsAsync(string typeName, long tenantId, long? excludeId = null);
    Task<bool> CategoryExistsAsync(long categoryId, long tenantId);
}
