using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class Job : ISoftDeletable
{
    public long JobId { get; set; }
    public long TenantId { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public DateOnly JobStartDate { get; set; }
    public DateOnly? JobEndDate { get; set; }
    public string? WorkLocation { get; set; }
    public JobStatusType JobStatus { get; set; } = JobStatusType.Scheduled;
    public decimal SubtotalAmount { get; set; }
    public decimal AdditionalAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public long? UpdatedBy { get; set; }

    // Navigation properties
    public virtual ICollection<JobVehicleLog> VehicleLogs { get; set; } = new List<JobVehicleLog>();
    public virtual ICollection<AdditionalJob> AdditionalJobs { get; set; } = new List<AdditionalJob>();
    public virtual ICollection<JobPayment> JobPayments { get; set; } = new List<JobPayment>();
}
