using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Identity;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Identity;

[Route("api/user-roles")]
public class UserRolesController : ApiControllerBase
{
    private readonly IUserRoleService _service;

    public UserRolesController(IUserRoleService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationFilterDto filter,
        [FromQuery] long? userId,
        [FromQuery] long? roleId,
        CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var tenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(tenantId, filter, userId, roleId, ct);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] CreateUserRoleMappingRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.AssignAsync(tenantId, actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> Sync([FromBody] SyncUserRolesRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.SyncAsync(tenantId, actorUserId, request, ct);
        return FromServiceResult(result);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long? tenantId, [FromBody] UpdateUserRoleMappingRequest request, CancellationToken ct)
    {
        var requestedTenantId = tenantId ?? (request.TenantId > 0 ? request.TenantId : (long?)null);
        if (!TryResolveTenantAndUser(requestedTenantId, out var resolvedTenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.UpdateAsync(resolvedTenantId, id, actorUserId, request, ct);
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
    public async Task<IActionResult> Remove(long id, [FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.RemoveAsync(resolvedTenantId, id, ct);
        return FromServiceResult(result);
    }
}
