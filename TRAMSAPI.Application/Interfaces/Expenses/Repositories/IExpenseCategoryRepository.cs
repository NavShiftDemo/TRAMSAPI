using TRAMSAPI.Application.DTOs.Expenses;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IExpenseCategoryRepository
{
    Task<IReadOnlyList<ExpenseCategory>> GetAllByTenantAsync(long tenantId, ExpenseCategoryFilterDto filter);
    Task<ExpenseCategory?> GetByIdAsync(long tenantId, long expenseCategoryId);
    Task<bool> ExistsByNameAsync(long tenantId, string categoryName, long? excludeCategoryId = null);
    Task<bool> HasExpensesAsync(long tenantId, long expenseCategoryId);
    Task<ExpenseCategory> AddAsync(ExpenseCategory category);
    Task UpdateAsync(ExpenseCategory category);
    Task DeleteAsync(ExpenseCategory category);
}
