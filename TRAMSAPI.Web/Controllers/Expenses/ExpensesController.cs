using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Expenses;

[Route("api/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly IExpenseService _service;

    public ExpensesController(
        IExpenseService service,
        ICurrentUser currentUser)
        : base(currentUser)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ExpenseFilterDto filter)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        filter.TenantId = resolvedTenantId;
        var result = await _service.GetAllAsync(filter);
        return FromServiceResult(result);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] ExpenseFilterDto filter)
    {
        if (!TryResolveTenantId(filter.TenantId, out var resolvedTenantId, out var error))
            return error!;

        filter.TenantId = resolvedTenantId;
        var result = await _service.GetSummaryAsync(filter);
        return FromServiceResult(result);
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        return FromServiceResult(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseRequestDto request)
    {
        var result = await _service.CreateAsync(request);
        return CreatedFromServiceResult(result, nameof(GetById), new { id = result.Data?.ExpenseId });
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateExpenseRequestDto request)
    {
        var result = await _service.UpdateAsync(id, request);
        return FromServiceResult(result);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _service.DeleteAsync(id);
        return FromServiceResult(result);
    }
}
