using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.VehicleMaintenanceRecords;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers;

[Route("api/vehicle-maintenance-records")]
public class VehicleMaintenanceRecordsController : BaseApiController
{
    private readonly IVehicleMaintenanceRecordService _recordService;

    public VehicleMaintenanceRecordsController(IVehicleMaintenanceRecordService recordService)
    {
        _recordService = recordService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] long? tenantId,
        [FromQuery] long? vehicleId,
        [FromQuery] long? maintenanceTypeId,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var result = await _recordService.GetAllAsync(
            tenantId,
            vehicleId,
            maintenanceTypeId,
            fromDate,
            toDate,
            cancellationToken);

        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _recordService.GetByIdAsync(id, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateVehicleMaintenanceRecordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _recordService.CreateAsync(request, cancellationToken);
        return CreatedFromServiceResult(
            result,
            nameof(GetById),
            new { id = result.Response.Data?.VehicleMaintenanceRecordId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(
        long id,
        [FromBody] UpdateVehicleMaintenanceRecordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _recordService.UpdateAsync(id, request, cancellationToken);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var result = await _recordService.DeleteAsync(id, cancellationToken);
        return FromServiceResult(result);
    }
}
