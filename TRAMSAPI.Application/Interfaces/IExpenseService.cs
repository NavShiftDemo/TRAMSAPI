using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Expenses;

namespace TRAMSAPI.Application.Interfaces;

public interface IExpenseService
{
    Task<ServiceResult<PagedResultDto<ExpenseDto>>> GetAllAsync(ExpenseFilterDto filter);
    Task<ServiceResult<ExpenseDto>> GetByIdAsync(long id);
    Task<ServiceResult<ExpenseSummaryDto>> GetSummaryAsync(ExpenseFilterDto filter);
    Task<ServiceResult<ExpenseDto>> CreateAsync(CreateExpenseRequestDto request);
    Task<ServiceResult<ExpenseDto>> UpdateAsync(long id, UpdateExpenseRequestDto request);
    Task<ServiceResult<bool>> DeleteAsync(long id);
}
