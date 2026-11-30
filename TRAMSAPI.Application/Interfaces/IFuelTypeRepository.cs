using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IFuelTypeRepository
{
    Task<FuelType> CreateAsync(FuelType entity);
    Task<IEnumerable<FuelType>> GetAllAsync(long tenantId);
    Task<FuelType?> GetByIdAsync(long id, long tenantId);
    Task<FuelType> UpdateAsync(FuelType entity);
    Task<bool> DeleteAsync(long id, long tenantId);
    Task<bool> ExistsAsync(string fuelName, long tenantId, long? excludeId = null);
}
