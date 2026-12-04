using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Maintenance;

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
        [FromQuery] PaginationFilterDto filter,
        [FromQuery] bool? isActive,
        CancellationToken cancellationToken)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _maintenanceTypeService.GetAllAsync(resolvedTenantId, isActive, filter, cancellationToken);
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
        if (!TryResolveMasterWriteContext(request.TenantId, out var resolvedTenantId, out var resolvedUserId, out var error))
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
        if (existing.Response.Data != null)
        {
            if (existing.Response.Data.TenantId == 0 && !IsDeveloper)
                return FailResponse(StatusCodes.Status403Forbidden, "Shared global master records (Tenant 0) can only be modified by system administrators.");

            if (!TryResolveTenantId(existing.Response.Data.TenantId, out _, out var error))
                return error!;
        }

        var result = await _maintenanceTypeService.UpdateAsync(id, request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var existing = await _maintenanceTypeService.GetByIdAsync(id, cancellationToken);
        if (existing.Response.Data != null)
        {
            if (existing.Response.Data.TenantId == 0 && !IsDeveloper)
                return FailResponse(StatusCodes.Status403Forbidden, "Shared global master records (Tenant 0) can only be deleted by system administrators.");

            if (!TryResolveTenantId(existing.Response.Data.TenantId, out _, out var error))
                return error!;
        }

        var result = await _maintenanceTypeService.DeleteAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
