using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

public class AdditionalJob : ISoftDeletable
{
    public long WaitingId { get; set; }
    public long TenantId { get; set; }
    public long JobId { get; set; }
    public long? JobVehicleLogId { get; set; }
    public DateTime WaitingStartTime { get; set; }
    public DateTime WaitingEndTime { get; set; }
    public decimal Amount { get; set; }
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public string? Reason { get; set; }

    // Navigation properties
    public virtual Job? Job { get; set; }
    public virtual JobVehicleLog? JobVehicleLog { get; set; }
}
