using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.DTOs.Expenses;

public class ExpenseCategoryFilterDto : PaginationFilterDto
{
    public bool? IsActive { get; set; }
}
