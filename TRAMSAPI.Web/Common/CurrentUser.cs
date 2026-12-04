using System.Security.Claims;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Common;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public long? UserId
    {
        get
        {
            var idClaim = User?.FindFirst("user_id")?.Value
                          ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return long.TryParse(idClaim, out var id) ? id : null;
        }
    }

    public long? TenantId
    {
        get
        {
            var tenantClaim = User?.FindFirst("tenant_id")?.Value;
            return long.TryParse(tenantClaim, out var id) ? id : null;
        }
    }

    public long? RequestedHeaderTenantId
    {
        get
        {
            var rawHeader = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            return long.TryParse(rawHeader, out var id) ? id : null;
        }
    }

    public bool IsSystemUser =>
        string.Equals(User?.FindFirst("is_system_user")?.Value, "true", StringComparison.OrdinalIgnoreCase);

    public string? Name =>
        User?.FindFirst(ClaimTypes.Name)?.Value
        ?? User?.FindFirst("name")?.Value;

    public string? Email =>
        User?.FindFirst(ClaimTypes.Email)?.Value
        ?? User?.FindFirst("email")?.Value;

    public string? PhoneNo =>
        User?.FindFirst("phone_no")?.Value;

    public string? IpAddress =>
        _httpContextAccessor.HttpContext?.Request.Headers["X-Forwarded-For"].FirstOrDefault()
        ?? _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? DeviceInfo =>
        _httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString();

    public IReadOnlyList<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        ?? new List<string>();

    public bool IsInRole(string roleName) =>
        Roles.Any(r => string.Equals(r, roleName, StringComparison.OrdinalIgnoreCase));
}
