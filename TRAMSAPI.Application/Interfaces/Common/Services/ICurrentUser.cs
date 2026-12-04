namespace TRAMSAPI.Application.Interfaces;

/// <summary>
/// Provides strongly-typed access to the current authenticated user's context across the application.
/// </summary>
public interface ICurrentUser
{
    long? UserId { get; }
    long? TenantId { get; }
    long? RequestedHeaderTenantId { get; }
    bool IsSystemUser { get; }
    string? Name { get; }
    string? Email { get; }
    string? PhoneNo { get; }
    string? IpAddress { get; }
    string? DeviceInfo { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string roleName);
}
