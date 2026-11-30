using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Application.Interfaces;

public interface IVehicleCategoryService
{
    Task<VehicleCategoryResponseDto> CreateAsync(CreateVehicleCategoryDto dto);
    Task<IEnumerable<VehicleCategoryResponseDto>> GetAllAsync(long tenantId);
    Task<VehicleCategoryResponseDto?> GetByIdAsync(long id, long tenantId);
    Task<VehicleCategoryResponseDto> UpdateAsync(long id, long tenantId, UpdateVehicleCategoryDto dto);
    Task<bool> DeleteAsync(long id, long tenantId);
}
