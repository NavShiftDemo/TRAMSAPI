using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class JobBillingItem : ISoftDeletable
{
    public long JobBillingItemId { get; set; }
    public long TenantId { get; set; }
    public long JobVehicleLogId { get; set; }
    public ChargeType ChargeType { get; set; }
    public UnitsType UnitType { get; set; }
    public decimal Quantity { get; set; }
    public decimal RatePerUnit { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public bool IsDelete { get; set; } = false;

    // Navigation properties
    public virtual JobVehicleLog? JobVehicleLog { get; set; }
}
