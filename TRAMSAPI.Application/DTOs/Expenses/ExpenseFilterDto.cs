namespace TRAMSAPI.Application.DTOs.Expenses;

public class ExpenseFilterDto
{
    public long? ExpenseCategoryId { get; set; }
    public long? VehicleId { get; set; }
    public long? VehicleMaintenanceRecordId { get; set; }
    public bool? IsForVehicle { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
    public string? PaymentMode { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
