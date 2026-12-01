using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Expenses;

[Authorize]
[ApiController]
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

    /// <summary>
    /// Gets a paginated and filtered list of expenses for the current tenant.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ExpenseFilterDto filter)
    {
        var result = await _service.GetAllAsync(filter);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Gets expense totals and category breakdown for the current tenant.
    /// </summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] ExpenseFilterDto filter)
    {
        var result = await _service.GetSummaryAsync(filter);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Gets a specific expense by ID.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Creates a new expense entry for the current tenant.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseRequestDto request)
    {
        var result = await _service.CreateAsync(request);
        if (!result.Success)
        {
            return MapError(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data!.ExpenseId },
            result.Data);
    }

    /// <summary>
    /// Updates an existing expense entry.
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateExpenseRequestDto request)
    {
        var result = await _service.UpdateAsync(id, request);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Deletes an expense entry.
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _service.DeleteAsync(id);
        return result.Success ? Ok(new { message = result.Message }) : MapError(result);
    }
}
