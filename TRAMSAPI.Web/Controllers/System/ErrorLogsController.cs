using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.System;

[Route("api/system/error-logs")]
public class ErrorLogsController : ApiControllerBase
{
    private readonly ISystemLogService _systemLogService;

    public ErrorLogsController(ISystemLogService systemLogService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _systemLogService = systemLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ErrorLogFilterDto filter, CancellationToken cancellationToken)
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

        var result = await _systemLogService.GetErrorLogsAsync(filter, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        var result = await _systemLogService.GetErrorLogByIdAsync(id, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPost("client")]
    [AllowAnonymous]
    public async Task<IActionResult> LogClientError(
        [FromBody] CreateClientErrorLogRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _systemLogService.LogClientErrorAsync(request, cancellationToken);
        return FromServiceResult(result);
    }
}
