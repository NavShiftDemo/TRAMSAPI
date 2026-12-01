namespace TRAMSAPI.Application.DTOs.Expenses;

public class ExpenseSummaryDto
{
    public decimal TotalAmount { get; set; }
    public int TotalCount { get; set; }
    public IReadOnlyList<ExpenseCategorySummaryDto> ByCategory { get; set; } = Array.Empty<ExpenseCategorySummaryDto>();
}

public class ExpenseCategorySummaryDto
{
    public long ExpenseCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}
