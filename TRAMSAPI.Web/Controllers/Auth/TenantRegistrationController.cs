using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.TenantRegistration;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Auth;

[Route("api/tenant-registration")]
[AllowAnonymous]
public class TenantRegistrationController : ApiControllerBase
{
    private readonly ITenantRegistrationService _registrationService;

    public TenantRegistrationController(
        ITenantRegistrationService registrationService,
        ICurrentUser currentUser)
        : base(currentUser)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] TenantRegistrationRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterTenantAsync(request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(
        [FromBody] VerifyTenantEmailRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationService.VerifyTenantEmailAsync(request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp(
        [FromBody] ResendTenantOtpRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationService.ResendVerificationOtpAsync(request, cancellationToken);
        return FromServiceResult(result);
    }
}
