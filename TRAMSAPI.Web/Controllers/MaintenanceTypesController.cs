using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.MaintenanceTypes;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers;

[Route("api/maintenance-types")]
public class MaintenanceTypesController : BaseApiController
{
    private readonly IMaintenanceTypeService _maintenanceTypeService;

    public MaintenanceTypesController(IMaintenanceTypeService maintenanceTypeService)
    {
        _maintenanceTypeService = maintenanceTypeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] long? tenantId,
        [FromQuery] bool? isActive,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceTypeService.GetAllAsync(tenantId, isActive, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceTypeService.GetByIdAsync(id, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMaintenanceTypeRequest request,
        CancellationToken cancellationToken)
    {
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
        var result = await _maintenanceTypeService.UpdateAsync(id, request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _maintenanceTypeService.DeleteAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
