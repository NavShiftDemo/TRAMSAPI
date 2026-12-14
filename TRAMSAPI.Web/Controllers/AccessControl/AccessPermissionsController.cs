using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.AccessControl;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.AccessControl;

[Route("api/access-permissions")]
public class AccessPermissionsController : ApiControllerBase
{
    private readonly IAccessPermissionService _service;

    public AccessPermissionsController(IAccessPermissionService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] AccessPermissionFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var tenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(tenantId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("matrix")]
    public async Task<IActionResult> GetMatrix([FromQuery] long? tenantId, [FromQuery] long? roleId, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(tenantId, out var resolvedTenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.GetMatrixAsync(resolvedTenantId, actorUserId, roleId, ct);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccessPermissionRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(tenantId, actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] SyncPermissionsRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.SyncAsync(tenantId, actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPatch("{id:long}/status")]
    public async Task<IActionResult> ToggleStatus(long id, [FromQuery] bool isActive, [FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.ToggleStatusAsync(resolvedTenantId, id, isActive, ct);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id, [FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.DeleteAsync(resolvedTenantId, id, ct);
        return FromServiceResult(result);
    }
}
