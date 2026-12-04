using TRAMSAPI.Application.DTOs.Auth;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.Interfaces;

public interface IAuthService
{
    Task<ServiceResult<LoginResponseDto>> LoginAsync(
        LoginRequestDto request,
        string? ipAddress = null,
        string? deviceInfo = null,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> LogoutAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<CurrentUserProfileDto>> GetCurrentProfileAsync(CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> ForgotPasswordAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<VerifyOtpResponseDto>> VerifyOtpAsync(
        VerifyOtpRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<bool>> ChangePasswordAsync(
        long userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default);
}
