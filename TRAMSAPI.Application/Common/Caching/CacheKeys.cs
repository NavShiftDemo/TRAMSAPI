namespace TRAMSAPI.Application.Common.Caching;

/// <summary>
/// Centralized cache key builders used with IMemoryCache across Application and Web layers.
/// </summary>
public static class CacheKeys
{
    public static string TenantRegistrationOtp(string email) =>
        $"tenant-reg:otp:{email.Trim().ToLowerInvariant()}";

    public static string ActiveUserStatus(long userId) =>
        $"auth:active-user:{userId}";

    public static string UserAllowedMenus(long tenantId, long userId) =>
        $"auth:menus:{tenantId}:{userId}";

    public static string TableListAll() =>
        "system:table-list:all";
}
