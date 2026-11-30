using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly IExpenseService _service;
    private readonly ILogger<ExpensesController> _logger;

    public ExpensesController(
        IExpenseService service,
        ILogger<ExpensesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets a paginated and filtered list of expenses for the current tenant.
    /// </summary>
    [HttpGet]
    public Task<IActionResult> GetAll([FromQuery] ExpenseFilterDto filter) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.GetAllAsync(filter);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "fetching expenses");

    /// <summary>
    /// Gets expense totals and category breakdown for the current tenant.
    /// </summary>
    [HttpGet("summary")]
    public Task<IActionResult> GetSummary([FromQuery] ExpenseFilterDto filter) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.GetSummaryAsync(filter);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "fetching the expense summary");

    /// <summary>
    /// Gets a specific expense by ID.
    /// </summary>
    [HttpGet("{id:long}")]
    public Task<IActionResult> GetById(long id) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "fetching the expense");

    /// <summary>
    /// Creates a new expense entry for the current tenant.
    /// </summary>
    [HttpPost]
    public Task<IActionResult> Create([FromBody] CreateExpenseRequestDto request) =>
        ExecuteAsync(_logger, async () =>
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
        }, "creating the expense");

    /// <summary>
    /// Updates an existing expense entry.
    /// </summary>
    [HttpPut("{id:long}")]
    public Task<IActionResult> Update(long id, [FromBody] UpdateExpenseRequestDto request) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.UpdateAsync(id, request);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "updating the expense");

    /// <summary>
    /// Deletes an expense entry.
    /// </summary>
    [HttpDelete("{id:long}")]
    public Task<IActionResult> Delete(long id) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.DeleteAsync(id);
            return result.Success ? Ok(new { message = result.Message }) : MapError(result);
        }, "deleting the expense");
}
