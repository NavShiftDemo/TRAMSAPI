using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class Job : ISoftDeletable
{
    public long JobId { get; set; }
    public long TenantId { get; set; }
    public long VehicleId { get; set; }
    public long? ImplementAssetId { get; set; }
    public long? RateCardId { get; set; }
    public UnitsType? UnitType { get; set; }
    public long DriverId { get; set; }
    public long CustomerId { get; set; }
    public decimal From { get; set; }
    public decimal? To { get; set; }
    public int? AdditionalDetails { get; set; }
    public decimal TotalAmount { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public long? UpdatedBy { get; set; }

    // Navigation properties
    public virtual Vehicle? Vehicle { get; set; }
    public virtual ImplementAsset? ImplementAsset { get; set; }
    public virtual RateCard? RateCard { get; set; }
    public virtual User? Driver { get; set; }
    public virtual ICollection<AdditionalJob> AdditionalJobs { get; set; } = new List<AdditionalJob>();
}
