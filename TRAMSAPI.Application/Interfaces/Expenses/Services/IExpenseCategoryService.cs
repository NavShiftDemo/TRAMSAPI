using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Expenses;

namespace TRAMSAPI.Application.Interfaces;

public interface IExpenseCategoryService
{
    Task<ServiceResult<PagedResultDto<ExpenseCategoryDto>>> GetAllAsync(ExpenseCategoryFilterDto filter);
    Task<ServiceResult<ExpenseCategoryDto>> GetByIdAsync(long id);
    Task<ServiceResult<ExpenseCategoryDto>> CreateAsync(CreateExpenseCategoryRequestDto request);
    Task<ServiceResult<ExpenseCategoryDto>> UpdateAsync(long id, UpdateExpenseCategoryRequestDto request);
    Task<ServiceResult<bool>> DeleteAsync(long id);
}
