using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.TenantRegistration;

namespace TRAMSAPI.Application.Interfaces;

public interface ITenantRegistrationService
{
    Task<ServiceResult<TenantRegistrationResponseDto>> RegisterTenantAsync(
        TenantRegistrationRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<VerifyTenantEmailResponseDto>> VerifyTenantEmailAsync(
        VerifyTenantEmailRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TenantRegistrationResponseDto>> ResendVerificationOtpAsync(
        ResendTenantOtpRequestDto request,
        CancellationToken cancellationToken = default);
}
