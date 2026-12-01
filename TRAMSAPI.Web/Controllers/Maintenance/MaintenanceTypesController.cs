using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Maintenance;

[ApiController]
[Authorize]
[Route("api/maintenance-types")]
public class MaintenanceTypesController : ApiControllerBase
{
    private readonly IMaintenanceTypeService _maintenanceTypeService;

    public MaintenanceTypesController(
        IMaintenanceTypeService maintenanceTypeService,
        ICurrentUser currentUser)
        : base(currentUser)
    {
        _maintenanceTypeService = maintenanceTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] long? tenantId,
        [FromQuery] bool? isActive,
        CancellationToken cancellationToken)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _maintenanceTypeService.GetAllAsync(resolvedTenantId, isActive, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceTypeService.GetByIdAsync(id, cancellationToken);
        if (result.Response.Data != null && !TryResolveTenantId(result.Response.Data.TenantId, out _, out var error))
            return error!;

        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMaintenanceTypeRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
            return error!;

        request.TenantId = resolvedTenantId;
        request.CreatedBy = resolvedUserId;

        var result = await _maintenanceTypeService.CreateAsync(request, cancellationToken);
        return CreatedFromServiceResult(
            result,
            nameof(GetById),
            new { id = result.Response.Data?.MaintenanceTypeId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateMaintenanceTypeRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await _maintenanceTypeService.GetByIdAsync(id, cancellationToken);
        if (existing.Response.Data != null && !TryResolveTenantId(existing.Response.Data.TenantId, out _, out var error))
            return error!;

        var result = await _maintenanceTypeService.UpdateAsync(id, request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var existing = await _maintenanceTypeService.GetByIdAsync(id, cancellationToken);
        if (existing.Response.Data != null && !TryResolveTenantId(existing.Response.Data.TenantId, out _, out var error))
            return error!;

        var result = await _maintenanceTypeService.DeleteAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
