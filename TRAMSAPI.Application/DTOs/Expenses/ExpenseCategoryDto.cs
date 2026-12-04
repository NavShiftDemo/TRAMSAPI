namespace TRAMSAPI.Application.DTOs.Expenses;

public class ExpenseCategoryDto
{
    public long ExpenseCategoryId { get; set; }
    public long TenantId { get; set; }
    public bool IsGlobal => TenantId == 0;
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
}
