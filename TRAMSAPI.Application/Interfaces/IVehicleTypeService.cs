using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleTypeService
{
    Task<VehicleTypeResponseDto> CreateAsync(CreateVehicleTypeDto dto);
    Task<IEnumerable<VehicleTypeResponseDto>> GetAllAsync(long tenantId);
    Task<VehicleTypeResponseDto?> GetByIdAsync(long id, long tenantId);
    Task<VehicleTypeResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleTypeDto dto);
    Task<bool> DeleteAsync(long id, long tenantId);
}
