using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;
    private readonly ICurrentUser _currentUser;

    public ExpenseService(
        IExpenseRepository repository,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<ServiceResult<PagedResultDto<ExpenseDto>>> GetAllAsync(ExpenseFilterDto filter) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<PagedResultDto<ExpenseDto>>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
            {
                return ServiceResult<PagedResultDto<ExpenseDto>>.Fail(
                    ServiceErrorType.Validation,
                    "FromDate cannot be later than ToDate.");
            }

            var pageNumber = Math.Max(1, filter.PageNumber);
            var pageSize = Math.Clamp(filter.PageSize, 1, 100);

            var (items, totalCount) = await _repository.GetPagedAsync(_currentUser.TenantId.Value, filter);

            var result = new PagedResultDto<ExpenseDto>
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            return ServiceResult<PagedResultDto<ExpenseDto>>.Ok(result);
        }, "fetching expenses");

    public Task<ServiceResult<ExpenseDto>> GetByIdAsync(long id) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<ExpenseDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var expense = await _repository.GetByIdAsync(_currentUser.TenantId.Value, id);
            if (expense == null)
            {
                return ServiceResult<ExpenseDto>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense not found.");
            }

            return ServiceResult<ExpenseDto>.Ok(MapToDto(expense));
        }, "fetching the expense");

    public Task<ServiceResult<ExpenseSummaryDto>> GetSummaryAsync(ExpenseFilterDto filter) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<ExpenseSummaryDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value > filter.ToDate.Value)
            {
                return ServiceResult<ExpenseSummaryDto>.Fail(
                    ServiceErrorType.Validation,
                    "FromDate cannot be later than ToDate.");
            }

            var summary = await _repository.GetSummaryAsync(_currentUser.TenantId.Value, filter);
            return ServiceResult<ExpenseSummaryDto>.Ok(summary);
        }, "fetching the expense summary");

    public Task<ServiceResult<ExpenseDto>> CreateAsync(CreateExpenseRequestDto request) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue || !_currentUser.UserId.HasValue)
            {
                return ServiceResult<ExpenseDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "User or tenant context is missing.");
            }

            var tenantId = _currentUser.TenantId.Value;

            var validationError = await ValidateExpenseReferencesAsync(
                tenantId,
                request.ExpenseCategoryId,
                request.IsForVehicle,
                request.VehicleId,
                request.VehicleMaintenanceRecordId,
                currentCategoryId: null);

            if (validationError != null)
            {
                return ServiceResult<ExpenseDto>.Fail(ServiceErrorType.Validation, validationError);
            }

            var expense = new Expense
            {
                TenantId = tenantId,
                ExpenseCategoryId = request.ExpenseCategoryId,
                IsForVehicle = request.IsForVehicle,
                VehicleId = request.IsForVehicle ? request.VehicleId : null,
                VehicleMaintenanceRecordId = request.IsForVehicle ? request.VehicleMaintenanceRecordId : null,
                ExpenseDate = request.ExpenseDate,
                Title = request.Title.Trim(),
                Amount = request.Amount,
                PaymentMode = request.PaymentMode.Trim(),
                VendorName = NormalizeOptionalText(request.VendorName),
                BillNumber = NormalizeOptionalText(request.BillNumber),
                Description = NormalizeOptionalText(request.Description),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _currentUser.UserId.Value
            };

            var created = await _repository.AddAsync(expense);
            return ServiceResult<ExpenseDto>.Ok(MapToDto(created), "Expense created successfully.");
        }, "creating the expense");

    public Task<ServiceResult<ExpenseDto>> UpdateAsync(long id, UpdateExpenseRequestDto request) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<ExpenseDto>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var tenantId = _currentUser.TenantId.Value;
            var expense = await _repository.GetByIdAsync(tenantId, id);
            if (expense == null)
            {
                return ServiceResult<ExpenseDto>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense not found.");
            }

            var validationError = await ValidateExpenseReferencesAsync(
                tenantId,
                request.ExpenseCategoryId,
                request.IsForVehicle,
                request.VehicleId,
                request.VehicleMaintenanceRecordId,
                currentCategoryId: expense.ExpenseCategoryId);

            if (validationError != null)
            {
                return ServiceResult<ExpenseDto>.Fail(ServiceErrorType.Validation, validationError);
            }

            expense.ExpenseCategoryId = request.ExpenseCategoryId;
            expense.IsForVehicle = request.IsForVehicle;
            expense.VehicleId = request.IsForVehicle ? request.VehicleId : null;
            expense.VehicleMaintenanceRecordId = request.IsForVehicle ? request.VehicleMaintenanceRecordId : null;
            expense.ExpenseDate = request.ExpenseDate;
            expense.Title = request.Title.Trim();
            expense.Amount = request.Amount;
            expense.PaymentMode = request.PaymentMode.Trim();
            expense.VendorName = NormalizeOptionalText(request.VendorName);
            expense.BillNumber = NormalizeOptionalText(request.BillNumber);
            expense.Description = NormalizeOptionalText(request.Description);

            await _repository.UpdateAsync(expense);

            var updated = await _repository.GetByIdAsync(tenantId, id);
            return ServiceResult<ExpenseDto>.Ok(MapToDto(updated!), "Expense updated successfully.");
        }, "updating the expense");

    public Task<ServiceResult<bool>> DeleteAsync(long id) =>
        ExecuteAsync(async () =>
        {
            if (!_currentUser.TenantId.HasValue)
            {
                return ServiceResult<bool>.Fail(
                    ServiceErrorType.Unauthorized,
                    "Tenant context is missing.");
            }

            var expense = await _repository.GetByIdAsync(_currentUser.TenantId.Value, id);
            if (expense == null)
            {
                return ServiceResult<bool>.Fail(
                    ServiceErrorType.NotFound,
                    "Expense not found.");
            }

            await _repository.DeleteAsync(expense);
            return ServiceResult<bool>.Ok(true, "Expense deleted successfully.");
        }, "deleting the expense");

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

    private async Task<string?> ValidateExpenseReferencesAsync(
        long tenantId,
        long expenseCategoryId,
        bool isForVehicle,
        long? vehicleId,
        long? vehicleMaintenanceRecordId,
        long? currentCategoryId)
    {
        var category = await _repository.GetCategoryAsync(tenantId, expenseCategoryId);
        if (category == null)
        {
            return "Invalid expense category.";
        }

        // Allow retaining an already-assigned category on update even if later deactivated,
        // but require newly selected categories to be active.
        if (!category.IsActive && expenseCategoryId != currentCategoryId)
        {
            return "Selected expense category is inactive.";
        }

        if (!isForVehicle && (vehicleId.HasValue || vehicleMaintenanceRecordId.HasValue))
        {
            return "VehicleId and VehicleMaintenanceRecordId can only be set when IsForVehicle is true.";
        }

        if (vehicleId.HasValue)
        {
            var vehicleExists = await _repository.VehicleExistsAsync(tenantId, vehicleId.Value);
            if (!vehicleExists)
            {
                return "Invalid vehicle.";
            }
        }

        if (vehicleMaintenanceRecordId.HasValue)
        {
            var maintenanceRecord = await _repository.GetMaintenanceRecordAsync(tenantId, vehicleMaintenanceRecordId.Value);
            if (maintenanceRecord == null)
            {
                return "Invalid vehicle maintenance record.";
            }

            if (vehicleId.HasValue && maintenanceRecord.VehicleId != vehicleId.Value)
            {
                return "The specified maintenance record does not belong to the selected vehicle.";
            }
        }

        return null;
    }

    private static string? NormalizeOptionalText(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ExpenseDto MapToDto(Expense expense) => new()
    {
        ExpenseId = expense.ExpenseId,
        TenantId = expense.TenantId,
        ExpenseCategoryId = expense.ExpenseCategoryId,
        CategoryName = expense.ExpenseCategory?.CategoryName,
        IsForVehicle = expense.IsForVehicle,
        VehicleId = expense.VehicleId,
        VehicleNumber = expense.Vehicle?.VehicleNumber,
        VehicleMaintenanceRecordId = expense.VehicleMaintenanceRecordId,
        ExpenseDate = expense.ExpenseDate,
        Title = expense.Title,
        Amount = expense.Amount,
        PaymentMode = expense.PaymentMode,
        VendorName = expense.VendorName,
        BillNumber = expense.BillNumber,
        Description = expense.Description,
        CreatedAt = expense.CreatedAt,
        CreatedBy = expense.CreatedBy
    };
}
