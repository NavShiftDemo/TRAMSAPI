using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs;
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
        try
        {
            var result = await _registrationService.RegisterTenantAsync(request);

            if (!result)
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Data = null,
                    Message = "Tenant registration failed."
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status200OK,
                Data = null,
                Message = "Company and owner registered successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiResponseDto<object>
            {
                StatusCode = StatusCodes.Status409Conflict,
                Data = null,
                Message = ex.Message
            });
        }
    }
}
