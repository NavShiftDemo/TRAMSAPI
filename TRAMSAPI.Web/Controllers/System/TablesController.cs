using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.System;

[Route("api/system/tables")]
public class TablesController : ApiControllerBase
{
    private readonly ISystemLogService _systemLogService;

    public TablesController(ISystemLogService systemLogService, ICurrentUser currentUser)
        : base(currentUser)
    {
        _systemLogService = systemLogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _systemLogService.GetTablesAsync(filter, cancellationToken);
        return FromServiceResult(result);
    }
}
