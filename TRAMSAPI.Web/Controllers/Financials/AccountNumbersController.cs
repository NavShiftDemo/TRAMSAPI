using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Financials;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Financials;

[Route("api/accounts")]
public class AccountNumbersController : ApiControllerBase
{
    private readonly IAccountNumberService _service;
    private readonly IIfscLookupService _ifscService;

    public AccountNumbersController(
        IAccountNumberService service,
        IIfscLookupService ifscService,
        ICurrentUser currentUser) : base(currentUser)
    {
        _service = service;
        _ifscService = ifscService;
    }

    [HttpGet("ifsc/{ifsc}")]
    public async Task<IActionResult> LookupIfsc(string ifsc, CancellationToken ct)
    {
        var result = await _ifscService.LookupAsync(ifsc, ct);
        return FromServiceResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] long? userId, [FromQuery] PaginationFilterDto filter, CancellationToken ct)
    {
        if (!TryResolveTenantId(filter.TenantId, out var tenantId, out var error))
            return error!;

        var result = await _service.GetAllAsync(tenantId, userId, filter, ct);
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

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountNumberRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantAndUser(request.TenantId, out var tenantId, out var actorUserId, out var error))
            return error!;

        var result = await _service.CreateAsync(tenantId, actorUserId, request, ct);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.AccountId, tenantId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromQuery] long? tenantId, [FromBody] UpdateAccountNumberRequest request, CancellationToken ct)
    {
        if (!TryResolveTenantId(tenantId, out var resolvedTenantId, out var error))
            return error!;

        var result = await _service.UpdateAsync(resolvedTenantId, id, request, ct);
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
