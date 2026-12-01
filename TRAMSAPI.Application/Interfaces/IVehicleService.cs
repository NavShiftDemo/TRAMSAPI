using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleService
{
    Task<VehicleResponseDto> CreateAsync(CreateVehicleDto dto);
    Task<IEnumerable<VehicleResponseDto>> GetAllAsync(long tenantId);
    Task<VehicleResponseDto?> GetByIdAsync(long id, long tenantId);
    Task<VehicleResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleDto dto);
    Task<bool> DeleteAsync(long id, long tenantId);
}
