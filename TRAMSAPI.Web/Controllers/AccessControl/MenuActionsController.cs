using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[Route("api/menu-actions")]
public class MenuActionsController : ApiControllerBase
{
    private readonly IMenuActionService _service;

    public MenuActionsController(IMenuActionService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? menuId, [FromQuery] PaginationFilterDto filter, CancellationToken ct)
    {
        var result = await _service.GetAllAsync(menuId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpPost]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Create([FromBody] CreateMenuActionRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPost("sync")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Sync([FromBody] SyncMenuActionsRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.SyncAsync(actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateMenuActionRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.UpdateAsync(id, actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPatch("{id:long}/status")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> ToggleStatus(long id, [FromQuery] bool isActive, CancellationToken ct)
    {
        var result = await _service.ToggleStatusAsync(id, isActive, ct);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Delete(long id, CancellationToken ct)
    {
        var result = await _service.DeleteAsync(id, ct);
        return FromServiceResult(result);
    }
}
