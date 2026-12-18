using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

public class JobVehicleLog : ISoftDeletable
{
    public long JobVehicleLogId { get; set; }
    public long TenantId { get; set; }
    public long JobId { get; set; }
    public DateOnly WorkDate { get; set; }
    public long VehicleId { get; set; }
    public long? ImplementAssetId { get; set; }
    public long? RateCardId { get; set; }
    public decimal? StartReading { get; set; }
    public decimal? EndReading { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal LineTotalAmount { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public bool IsDelete { get; set; } = false;

    // Navigation properties
    public virtual Job? Job { get; set; }
    public virtual Vehicle? Vehicle { get; set; }
    public virtual ImplementAsset? ImplementAsset { get; set; }
    public virtual RateCard? RateCard { get; set; }
    public virtual ICollection<JobBillingItem> BillingItems { get; set; } = new List<JobBillingItem>();
    public virtual ICollection<JobCrewAssignment> CrewAssignments { get; set; } = new List<JobCrewAssignment>();
    public virtual ICollection<AdditionalJob> AdditionalJobs { get; set; } = new List<AdditionalJob>();
}
