
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.TenantRegistration;

namespace TRAMSAPI.Application.Interfaces;

public interface ITenantRegistrationService
{
    Task<ServiceResult<bool>> RegisterTenantAsync(
        TenantRegistrationRequestDto request);
}
