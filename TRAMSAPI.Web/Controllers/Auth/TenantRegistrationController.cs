using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.TenantRegistration;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers.Auth;

[ApiController]
[Route("api/tenant-registration")]
[AllowAnonymous]
public class TenantRegistrationController : ControllerBase
{
    private readonly ITenantRegistrationService _registrationService;

    public TenantRegistrationController(
        ITenantRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] TenantRegistrationRequestDto request)
    {
        var result = await _registrationService.RegisterTenantAsync(request);

        if (!result.Success)
        {
            return result.ErrorType switch
            {
                ServiceErrorType.Validation =>
                    BadRequest(ApiResponse<bool>.Fail(result.Message)),

                ServiceErrorType.Conflict =>
                    Conflict(ApiResponse<bool>.Fail(result.Message)),

                ServiceErrorType.Unauthorized =>
                    Unauthorized(ApiResponse<bool>.Fail(result.Message)),

                ServiceErrorType.NotFound =>
                    NotFound(ApiResponse<bool>.Fail(result.Message)),

                _ =>
                    StatusCode(
                        StatusCodes.Status500InternalServerError,
                        ApiResponse<bool>.Fail(result.Message))
            };
        }

        return StatusCode(
            StatusCodes.Status201Created,
            ApiResponse<bool>.Ok(result.Data!, result.Message));
    }
}
