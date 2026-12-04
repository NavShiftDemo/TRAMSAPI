using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface ITenantRegistrationRepository
{
    Task<bool> CompanyEmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task<bool> OwnerEmailExistsAsync(string email, CancellationToken cancellationToken = default);

    Task RegisterAsync(
        TenantMaster tenant,
        User owner,
        Role ownerRole,
        UserRoleMapping userRoleMapping,
        UserOtpVerification otpVerification,
        CancellationToken cancellationToken = default);

    Task<User?> GetOwnerByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<UserOtpVerification?> GetLatestEmailVerificationOtpAsync(long userId, CancellationToken cancellationToken = default);

    Task SaveEmailVerificationOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default);

    Task UpdateOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default);

    Task ActivateTenantAndOwnerAsync(
        long tenantId,
        long userId,
        long? otpId,
        CancellationToken cancellationToken = default);
}
