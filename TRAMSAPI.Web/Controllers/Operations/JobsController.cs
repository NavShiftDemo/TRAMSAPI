using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Operations;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Operations;

[Route("api/jobs")]
public class JobsController : ApiControllerBase
{
    private readonly IJobService _service;

    public JobsController(IJobService service, ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] JobFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var tenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(tenantId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id, [FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetByIdAsync(resolvedTenantId, id, ct);
        return FromServiceResult(result);
    }

    [HttpGet("vehicle-setup")]
    public async Task<IActionResult> GetVehicleSetup(
        [FromQuery] long vehicleId,
        [FromQuery] long? implementAssetId,
        [FromQuery] long? customerId,
        [FromQuery] long? tenantId,
        CancellationToken ct)
    {
        if (vehicleId <= 0)
            return FailResponse(StatusCodes.Status400BadRequest, "VehicleId must be greater than zero.");

        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetVehicleSetupAsync(resolvedTenantId, vehicleId, implementAssetId, customerId, ct);
        return FromServiceResult(result);
    }

    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomers([FromQuery] PaginationFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var tenantId, out var error))
            return error!;

        var result = await _service.GetCustomersAsync(tenantId, filter, ct);
        return FromServiceResult(result);
    }

    [HttpGet("crew-candidates")]
    public async Task<IActionResult> GetCrewCandidates([FromQuery] string? search, [FromQuery] long? tenantId, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.GetCrewCandidatesAsync(resolvedTenantId, search, ct);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(tenantId, actorUserId, request, ct);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.JobId, tenantId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long? tenantId, [FromBody] UpdateJobRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(tenantId, out var resolvedTenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.UpdateAsync(resolvedTenantId, id, actorUserId, request, ct);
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
