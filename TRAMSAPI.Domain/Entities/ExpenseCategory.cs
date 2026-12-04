using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

public class ExpenseCategory : ISoftDeletable
{
    public long ExpenseCategoryId { get; set; }
    public long TenantId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long CreatedBy { get; set; }

    // Navigation properties
    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
