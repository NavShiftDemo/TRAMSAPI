using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;

namespace TRAMSAPI.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/expense-categories")]
public class ExpenseCategoriesController : ApiControllerBase
{
    private readonly IExpenseCategoryService _service;
    private readonly ILogger<ExpenseCategoriesController> _logger;

    public ExpenseCategoriesController(
        IExpenseCategoryService service,
        ILogger<ExpenseCategoriesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Gets all expense categories for the current tenant.
    /// </summary>
    [HttpGet]
    public Task<IActionResult> GetAll([FromQuery] ExpenseCategoryFilterDto filter) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.GetAllAsync(filter);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "fetching expense categories");

    /// <summary>
    /// Gets a specific expense category by ID.
    /// </summary>
    [HttpGet("{id:long}")]
    public Task<IActionResult> GetById(long id) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "fetching the expense category");

    /// <summary>
    /// Creates a new expense category for the current tenant.
    /// </summary>
    [HttpPost]
    public Task<IActionResult> Create([FromBody] CreateExpenseCategoryRequestDto request) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.CreateAsync(request);
            if (!result.Success)
            {
                return MapError(result);
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Data!.ExpenseCategoryId },
                result.Data);
        }, "creating the expense category");

    /// <summary>
    /// Updates an existing expense category.
    /// </summary>
    [HttpPut("{id:long}")]
    public Task<IActionResult> Update(long id, [FromBody] UpdateExpenseCategoryRequestDto request) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.UpdateAsync(id, request);
            return result.Success ? Ok(result.Data) : MapError(result);
        }, "updating the expense category");

    /// <summary>
    /// Deletes an expense category if it is not referenced by any expenses.
    /// </summary>
    [HttpDelete("{id:long}")]
    public Task<IActionResult> Delete(long id) =>
        ExecuteAsync(_logger, async () =>
        {
            var result = await _service.DeleteAsync(id);
            return result.Success ? Ok(new { message = result.Message }) : MapError(result);
        }, "deleting the expense category");
}
