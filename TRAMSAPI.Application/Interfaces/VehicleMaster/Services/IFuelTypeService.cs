using TRAMSAPI.Application.DTOs;

namespace TRAMSAPI.Application.Interfaces;

public interface IFuelTypeService
{
    Task<FuelTypeResponseDto> CreateAsync(CreateFuelTypeDto dto);
    Task<IEnumerable<FuelTypeResponseDto>> GetAllAsync(long tenantId);
    Task<FuelTypeResponseDto?> GetByIdAsync(long id, long tenantId);
    Task<FuelTypeResponseDto> UpdateAsync(long id, long tenantId, UpdateFuelTypeDto dto);
    Task<bool> DeleteAsync(long id, long tenantId);
}
