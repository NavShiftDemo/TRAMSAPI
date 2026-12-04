using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.System;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.System;

[Route("api/system/data-audits")]
public class DataAuditsController : ApiControllerBase
{
    private readonly ISystemLogService _systemLogService;

    public DataAuditsController(ISystemLogService systemLogService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _systemLogService = systemLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DataAuditFilterDto filter, CancellationToken cancellationToken)
    {
        if (!CurrentUser.IsSystemUser || !CurrentUser.IsInRole("Developer"))
        {
            return FailResponse(StatusCodes.Status403Forbidden, "Data audit access is restricted to active system Developer accounts.");
        }

        filter.TenantId ??= CurrentUser.RequestedHeaderTenantId;
        if (filter.TenantId == 0)
        {
            filter.TenantId = null;
        }

        var result = await _systemLogService.GetDataAuditsAsync(filter, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        if (!CurrentUser.IsSystemUser || !CurrentUser.IsInRole("Developer"))
        {
            return FailResponse(StatusCodes.Status403Forbidden, "Data audit access is restricted to active system Developer accounts.");
        }

        var result = await _systemLogService.GetDataAuditByIdAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
