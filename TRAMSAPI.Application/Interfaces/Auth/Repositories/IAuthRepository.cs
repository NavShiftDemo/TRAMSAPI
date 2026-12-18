using TRAMSAPI.Application.DTOs.Auth;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Application.Interfaces;

public interface IAuthRepository
{
    Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetUserByIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<(long TenantId, bool IsUserActive, bool IsTenantActive)?> GetAccountStatusAsync(long userId, CancellationToken cancellationToken = default);
    Task<List<AllowedMenuDto>> GetAllowedMenusAsync(long userId, long tenantId, IReadOnlyList<long> roleIds, IReadOnlyList<string> roleNames, bool isSystemUser = false, CancellationToken cancellationToken = default);
    Task RecordLoginHistoryAsync(UserLoginHistory history, CancellationToken cancellationToken = default);
    Task SaveOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default);
    Task<UserOtpVerification?> GetLatestOtpAsync(long userId, Purpose purpose, CancellationToken cancellationToken = default);
    Task UpdateOtpAsync(UserOtpVerification otp, CancellationToken cancellationToken = default);
    Task<bool> UpdatePasswordAsync(long userId, string newHashedPassword, CancellationToken cancellationToken = default);
}
