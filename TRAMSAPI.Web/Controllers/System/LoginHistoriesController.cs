using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.System;

[Route("api/system/login-histories")]
public class LoginHistoriesController : ApiControllerBase
{
    private readonly ISystemLogService _systemLogService;

    public LoginHistoriesController(ISystemLogService systemLogService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _systemLogService = systemLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] UserLoginHistoryFilterDto filter, CancellationToken cancellationToken)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        if (CurrentUser.IsInRole("Developer"))
        {
            filter.TenantId ??= CurrentUser.RequestedHeaderTenantId;
            if (filter.TenantId == 0)
            {
                filter.TenantId = null;
            }
        }
        else
        {
            filter.TenantId = resolvedTenantId;
        }

        var result = await _systemLogService.GetLoginHistoriesAsync(filter, cancellationToken);
        return FromServiceResult(result);
    }
}
