using System.Net;
using System.Text.Json;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Middleware;

/// <summary>
/// Ensures that authenticated requests contain valid user/tenant claims and belong to active, non-deleted accounts.
/// Prevents deactivated or soft-deleted users/tenants from using non-expired JWT tokens.
/// </summary>
public class ActiveAccountValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ActiveAccountValidationMiddleware> _logger;

    public ActiveAccountValidationMiddleware(
        RequestDelegate next,
        ILogger<ActiveAccountValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ICurrentUser currentUser,
        IAuthRepository authRepository)
    {
        if (currentUser.IsAuthenticated)
        {
            if (!currentUser.UserId.HasValue || currentUser.UserId.Value <= 0 ||
                !currentUser.TenantId.HasValue || currentUser.TenantId.Value <= 0)
            {
                _logger.LogWarning(">>> [TOKEN REJECTED] Authenticated token missing valid user_id or tenant_id claims.");
                await WriteUnauthorizedAsync(
                    context,
                    "InvalidTokenClaims",
                    "Invalid or incomplete authentication token claims.");
                return;
            }

            var user = await authRepository.GetUserByIdAsync(currentUser.UserId.Value);

            if (user == null ||
                !user.IsActive ||
                user.IsDelete ||
                user.TenantId != currentUser.TenantId.Value ||
                user.Tenant == null ||
                !user.Tenant.IsActive ||
                user.Tenant.IsDelete)
            {
                _logger.LogWarning(
                    ">>> [ACCOUNT REJECTED] Access revoked for User {UserId} (Tenant {TenantId}). UserActive: {IsActive}, UserDeleted: {IsDelete}, TenantActive: {TenantActive}",
                    currentUser.UserId.Value,
                    currentUser.TenantId.Value,
                    user?.IsActive,
                    user?.IsDelete,
                    user?.Tenant?.IsActive);

                await WriteUnauthorizedAsync(
                    context,
                    "AccountDeactivated",
                    "Your account or organization is inactive. Please contact your administrator.");
                return;
            }
        }

        await _next(context);
    }

    private static Task WriteUnauthorizedAsync(HttpContext context, string error, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

        var response = new
        {
            statusCode = 401,
            error,
            message
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
