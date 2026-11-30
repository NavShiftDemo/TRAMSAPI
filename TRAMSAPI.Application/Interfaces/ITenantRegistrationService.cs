using TRAMSAPI.Application.DTOs.TenantRegistration;

namespace TRAMSAPI.Application.Interfaces;

public interface ITenantRegistrationService
{
    Task<bool> RegisterTenantAsync(TenantRegistrationRequestDto request);
}
