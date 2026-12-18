using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleRepository
{
    Task<Vehicle> CreateAsync(Vehicle entity);
    Task<IEnumerable<Vehicle>> GetAllAsync(long tenantId);
    Task<(IReadOnlyList<Vehicle> Items, int TotalCount)> GetPagedAsync(long tenantId, PaginationFilterDto filter);
    Task<Vehicle?> GetByIdAsync(long id, long tenantId);
    Task<Vehicle> UpdateAsync(Vehicle entity);
    Task<bool> DeleteAsync(long id, long tenantId);
    Task<bool> VehicleNumberExistsAsync(string vehicleNumber, long tenantId, long? excludeId = null);
    Task<bool> VehicleTypeExistsAsync(long vehicleTypeId, long tenantId);
    Task<bool> VehicleBrandExistsAsync(long vehicleBrandId, long tenantId);
    Task<bool> FuelTypeExistsAsync(long fuelTypeId, long tenantId);
    Task<(bool NumberExists, bool TypeExists, bool BrandExists, bool FuelExists)> ValidateVehicleReferencesAsync(
        string vehicleNumber,
        long vehicleTypeId,
        long vehicleBrandId,
        long fuelTypeId,
        long tenantId,
        long? excludeVehicleId = null);
}
