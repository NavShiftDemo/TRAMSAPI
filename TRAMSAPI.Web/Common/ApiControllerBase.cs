using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Common;

/// <summary>
/// Unified base controller providing JWT user/tenant resolution and standardized service result mapping.
/// </summary>
[Authorize]
public abstract class ApiControllerBase : ControllerBase
{
    protected readonly ICurrentUser CurrentUser;

    protected ApiControllerBase(ICurrentUser currentUser)
    {
        CurrentUser = currentUser;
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
            errorResult = Unauthorized(new
            {
                statusCode = 401,
                error = "InvalidTokenClaims",
                message = "Tenant context is missing from authentication token."
            });
            return false;
        }

        var tokenTenantId = CurrentUser.TenantId.Value;

        if (requestedTenantId.HasValue && requestedTenantId.Value > 0 && requestedTenantId.Value != tokenTenantId)
        {
            if (CurrentUser.Roles.Contains("Developer", StringComparer.OrdinalIgnoreCase))
            {
                tenantId = requestedTenantId.Value;
                return true;
            }

            errorResult = StatusCode(StatusCodes.Status403Forbidden, new
            {
                statusCode = 403,
                error = "Forbidden",
                message = "You are not authorized to access another tenant's resources."
            });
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
            errorResult = Unauthorized(new
            {
                statusCode = 401,
                error = "InvalidTokenClaims",
                message = "User context is missing from authentication token."
            });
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

    protected IActionResult MapError<T>(ServiceResult<T> result)
    {
        return result.ErrorType switch
        {
            ServiceErrorType.Unauthorized => Unauthorized(new { message = result.Message }),
            ServiceErrorType.NotFound => NotFound(new { message = result.Message }),
            ServiceErrorType.Conflict => Conflict(new { message = result.Message }),
            ServiceErrorType.InternalError => StatusCode(StatusCodes.Status500InternalServerError, new { message = result.Message }),
            _ => BadRequest(new { message = result.Message })
        };
    }

    protected IActionResult FromServiceResult<T>(MaintenanceResult<T> result)
    {
        return StatusCode(result.StatusCode, result.Response);
    }

    protected IActionResult CreatedFromServiceResult<T>(
        MaintenanceResult<T> result,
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
