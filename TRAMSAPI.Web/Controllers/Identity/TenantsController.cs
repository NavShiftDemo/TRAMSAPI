using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Identity;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Identity;

[Route("api/tenants")]
public class TenantsController : ApiControllerBase
{
    private readonly ITenantService _service;

    public TenantsController(ITenantService service, ICurrentUser currentUser) : base(currentUser)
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
    public async Task<IActionResult> Create([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(request, actorUserId, ct);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.TenantId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateTenantRequest request, CancellationToken ct)
    {
        if (!TryResolveUserId(out var actorUserId, out var error))
            return error!;

        var result = await _service.UpdateAsync(id, request, actorUserId, ct);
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
