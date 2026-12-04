using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[Route("api/actions")]
public class ActionsController : ApiControllerBase
{
    private readonly IActionService _service;

    public ActionsController(IActionService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationFilterDto filter, CancellationToken ct)
    {
        var result = await _service.GetAllAsync(filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return FromServiceResult(result);
    }

    [HttpPost]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Create([FromBody] CreateActionRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(actorUserId, request, ct);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.ActionId });
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = "Developer")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateActionRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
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
