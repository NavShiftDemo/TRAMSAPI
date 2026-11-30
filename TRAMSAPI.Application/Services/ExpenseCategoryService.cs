using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class ExpenseCategoryService : IExpenseCategoryService
{
    private readonly IExpenseCategoryRepository _repository;
    private readonly ICurrentUser _currentUser;

    public ExpenseCategoryService(
        IExpenseCategoryRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<ServiceResult<IReadOnlyList<ExpenseCategoryDto>>> GetAllAsync(ExpenseCategoryFilterDto filter) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<IReadOnlyList<ExpenseCategoryDto>>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var categories = await _repository.GetAllByTenantAsync(_currentUser.TenantId.Value, filter);
            var dtos = categories.Select(MapToDto).ToList();

            return ServiceResult<IReadOnlyList<ExpenseCategoryDto>>.Ok(dtos);
        }, "fetching expense categories");

    public Task<ServiceResult<ExpenseCategoryDto>> GetByIdAsync(long id) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var category = await _repository.GetByIdAsync(_currentUser.TenantId.Value, id);
            if (category == null)
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense category not found.");
            }

            return ServiceResult<ExpenseCategoryDto>.Ok(MapToDto(category));
        }, "fetching the expense category");

    public Task<ServiceResult<ExpenseCategoryDto>> CreateAsync(CreateExpenseCategoryRequestDto request) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue || !_currentUser.UserId.HasValue)
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "User or tenant context is missing.");
            }

            var tenantId = _currentUser.TenantId.Value;
            var categoryName = request.CategoryName.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Validation,
                    "Category name is required.");
            }

            if (await _repository.ExistsByNameAsync(tenantId, categoryName))
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Conflict,
                    $"Expense category '{categoryName}' already exists.");
            }

            var category = new ExpenseCategory
            {
                TenantId = tenantId,
                CategoryName = categoryName,
                Description = NormalizeOptionalText(request.Description),
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUser.UserId.Value
            };

            var created = await _repository.AddAsync(category);
            return ServiceResult<ExpenseCategoryDto>.Ok(MapToDto(created), "Expense category created successfully.");
        }, "creating the expense category");

    public Task<ServiceResult<ExpenseCategoryDto>> UpdateAsync(long id, UpdateExpenseCategoryRequestDto request) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var tenantId = _currentUser.TenantId.Value;
            var category = await _repository.GetByIdAsync(tenantId, id);
            if (category == null)
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense category not found.");
            }

            var categoryName = request.CategoryName.Trim();
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Validation,
                    "Category name is required.");
            }

            if (await _repository.ExistsByNameAsync(tenantId, categoryName, excludeCategoryId: id))
            {
                return ServiceResult<ExpenseCategoryDto>.Fail(
                    ServiceErrorType.Conflict,
                    $"Expense category '{categoryName}' already exists.");
            }

            category.CategoryName = categoryName;
            category.Description = NormalizeOptionalText(request.Description);
            category.IsActive = request.IsActive;

            await _repository.UpdateAsync(category);
            return ServiceResult<ExpenseCategoryDto>.Ok(MapToDto(category), "Expense category updated successfully.");
        }, "updating the expense category");

    public Task<ServiceResult<bool>> DeleteAsync(long id) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<bool>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var tenantId = _currentUser.TenantId.Value;
            var category = await _repository.GetByIdAsync(tenantId, id);
            if (category == null)
            {
                return ServiceResult<bool>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense category not found.");
            }

            if (await _repository.HasExpensesAsync(tenantId, id))
            {
                return ServiceResult<bool>.Fail(
                    ServiceErrorType.Conflict,
                    "Cannot delete this expense category because it is used by existing expenses. Deactivate it instead.");
            }

            await _repository.DeleteAsync(category);
            return ServiceResult<bool>.Ok(true, "Expense category deleted successfully.");
        }, "deleting the expense category");

    // ── Private helpers ─────────────────────────────────────────────────────

    private static async Task<ServiceResult<T>> ExecuteAsync<T>(
        Func<Task<ServiceResult<T>>> operation,
        string operationDescription)
    {
        try
        {
            return await operation();
        }
        catch (Exception)
        {
            return ServiceResult<T>.Fail(
                ServiceErrorType.InternalError,
                $"An unexpected error occurred while {operationDescription}.");
        }
    }

    private static string? NormalizeOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ExpenseCategoryDto MapToDto(ExpenseCategory category) => new()
    {
        ExpenseCategoryId = category.ExpenseCategoryId,
        TenantId = category.TenantId,
        CategoryName = category.CategoryName,
        Description = category.Description,
        IsActive = category.IsActive,
        CreatedAt = category.CreatedAt,
        CreatedBy = category.CreatedBy
    };
}
