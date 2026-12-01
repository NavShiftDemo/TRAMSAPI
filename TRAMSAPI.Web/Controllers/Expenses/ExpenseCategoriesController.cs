using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Web.Common;

namespace TRAMSAPI.Web.Controllers.Expenses;

[Authorize]
[ApiController]
[Route("api/expense-categories")]
public class ExpenseCategoriesController : ApiControllerBase
{
    private readonly IExpenseCategoryService _service;

    public ExpenseCategoriesController(
        IExpenseCategoryService service,
        ICurrentUser currentUser)
        : base(currentUser)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all expense categories for the current tenant.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ExpenseCategoryFilterDto filter)
    {
        var result = await _service.GetAllAsync(filter);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Gets a specific expense category by ID.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Creates a new expense category for the current tenant.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseCategoryRequestDto request)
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
    }

    /// <summary>
    /// Updates an existing expense category.
    /// </summary>
    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] UpdateExpenseCategoryRequestDto request)
    {
        var result = await _service.UpdateAsync(id, request);
        return result.Success ? Ok(result.Data) : MapError(result);
    }

    /// <summary>
    /// Deletes an expense category if it is not referenced by any expenses.
    /// </summary>
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var result = await _service.DeleteAsync(id);
        return result.Success ? Ok(new { message = result.Message }) : MapError(result);
    }
}
