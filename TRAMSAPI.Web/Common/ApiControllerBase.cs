using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Common;

/// <summary>
/// Unified base controller providing JWT user/tenant resolution and standardized service result mapping.
/// </summary>
[ApiController]
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    protected readonly ICurrentUser CurrentUser;

    protected bool IsDeveloper =>
        CurrentUser.Roles.Contains("Developer", StringComparer.OrdinalIgnoreCase);

    protected bool IsActiveSystemDeveloper =>
        CurrentUser.IsSystemUser && IsDeveloper;

    protected ApiControllerBase(ICurrentUser currentUser)
    {
        CurrentUser = currentUser;
    }

    /// <summary>
    /// Resolves tenant and user ID strictly from JWT claims for master data writes.
    /// Developers may explicitly pass requestedTenantId = 0 (shared across all tenants) or a target tenant;
    /// non-Developer users always save strictly against their own token TenantId.
    /// </summary>
    protected bool TryResolveMasterWriteContext(
        long? requestedTenantId,
        out long tenantId,
        out long userId,
        out IActionResult? errorResult)
    {
        tenantId = 0;
        userId = 0;
        errorResult = null;

        if (!CurrentUser.TenantId.HasValue || CurrentUser.TenantId.Value <= 0)
        {
            errorResult = Unauthorized(ApiResponse.Fail(
                "Tenant context is missing from authentication token.",
                StatusCodes.Status401Unauthorized,
                traceId: HttpContext.TraceIdentifier));
            return false;
        }

        if (!TryResolveUserId(out userId, out errorResult))
        {
            return false;
        }

        var tokenTenantId = CurrentUser.TenantId.Value;
        var effectiveRequestedTenantId = requestedTenantId ?? CurrentUser.RequestedHeaderTenantId;

        if (IsDeveloper && effectiveRequestedTenantId.HasValue && effectiveRequestedTenantId.Value >= 0)
        {
            tenantId = effectiveRequestedTenantId.Value;
            return true;
        }

        if (effectiveRequestedTenantId.HasValue && effectiveRequestedTenantId.Value > 0 && effectiveRequestedTenantId.Value != tokenTenantId)
        {
            errorResult = StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(
                "You are not authorized to save records for another tenant.",
                StatusCodes.Status403Forbidden,
                traceId: HttpContext.TraceIdentifier));
            return false;
        }

        tenantId = tokenTenantId;
        return true;
    }

    /// <summary>
    /// Resolves the active tenant ID from verified JWT claims. Allows cross-tenant override only for Developer role.
    /// </summary>
    protected bool TryResolveTenantId(long? requestedTenantId, out long tenantId, out IActionResult? errorResult)
    {
        tenantId = 0;
        errorResult = null;

        if (!CurrentUser.TenantId.HasValue || CurrentUser.TenantId.Value <= 0)
        {
            errorResult = Unauthorized(ApiResponse.Fail(
                "Tenant context is missing from authentication token.",
                StatusCodes.Status401Unauthorized,
                traceId: HttpContext.TraceIdentifier));
            return false;
        }

        var tokenTenantId = CurrentUser.TenantId.Value;
        var effectiveRequestedTenantId = requestedTenantId ?? CurrentUser.RequestedHeaderTenantId;

        if (effectiveRequestedTenantId.HasValue && effectiveRequestedTenantId.Value > 0 && effectiveRequestedTenantId.Value != tokenTenantId)
        {
            if (CurrentUser.Roles.Contains("Developer", StringComparer.OrdinalIgnoreCase))
            {
                tenantId = effectiveRequestedTenantId.Value;
                return true;
            }

            errorResult = StatusCode(StatusCodes.Status403Forbidden, ApiResponse.Fail(
                "You are not authorized to access another tenant's resources.",
                StatusCodes.Status403Forbidden,
                traceId: HttpContext.TraceIdentifier));
            return false;
        }

        tenantId = tokenTenantId;
        return true;
    }

    /// <summary>
    /// Resolves the authenticated user ID from verified JWT claims.
    /// </summary>
    protected bool TryResolveUserId(out long userId, out IActionResult? errorResult)
    {
        userId = 0;
        errorResult = null;

        if (!CurrentUser.UserId.HasValue || CurrentUser.UserId.Value <= 0)
        {
            errorResult = Unauthorized(ApiResponse.Fail(
                "User context is missing from authentication token.",
                StatusCodes.Status401Unauthorized,
                traceId: HttpContext.TraceIdentifier));
            return false;
        }

        userId = CurrentUser.UserId.Value;
        return true;
    }

    /// <summary>
    /// Resolves both tenant ID and user ID from verified JWT claims in one call.
    /// </summary>
    protected bool TryResolveTenantAndUser(long? requestedTenantId, out long tenantId, out long userId, out IActionResult? errorResult)
    {
        userId = 0;
        if (!TryResolveTenantId(requestedTenantId, out tenantId, out errorResult))
        {
            return false;
        }

        return TryResolveUserId(out userId, out errorResult);
    }

    protected IActionResult MapError<T>(ServiceResult<T> result) => FromServiceResult(result);

    protected IActionResult OkResponse<T>(T data, string message = "Success") =>
        Ok(ApiResponse<T>.Ok(data, message, StatusCodes.Status200OK));

    protected IActionResult FailResponse(int statusCode, string message, IReadOnlyList<string>? errors = null) =>
        StatusCode(statusCode, ApiResponse.Fail(message, statusCode, errors, HttpContext.TraceIdentifier));

    protected IActionResult FromServiceResult<T>(ServiceResult<T> result)
    {
        return StatusCode(result.StatusCode, result.Response);
    }

    protected IActionResult CreatedFromServiceResult<T>(
        ServiceResult<T> result,
        string actionName,
        object? routeValues)
    {
        if (result.StatusCode == StatusCodes.Status201Created)
        {
            return CreatedAtAction(actionName, routeValues, result.Response);
        }

        return StatusCode(result.StatusCode, result.Response);
    }
}
