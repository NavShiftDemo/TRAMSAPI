using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleBrandService
{
    Task<VehicleBrandResponseDto> CreateAsync(CreateVehicleBrandDto dto);
    Task<IEnumerable<VehicleBrandResponseDto>> GetAllAsync(long tenantId);
    Task<VehicleBrandResponseDto?> GetByIdAsync(long id, long tenantId);
    Task<VehicleBrandResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleBrandDto dto);
    Task<bool> DeleteAsync(long id, long tenantId);
}
