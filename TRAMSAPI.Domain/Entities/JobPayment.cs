using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class JobPayment : ISoftDeletable
{
    public long JobPaymentId { get; set; }
    public long TenantId { get; set; }
    public long JobId { get; set; }
    public string JobKey { get; set; } = string.Empty;
    public decimal CollectedAmount { get; set; }
    public decimal? Discount { get; set; }
    public SettlementType? SettlementStatus { get; set; }
    public string? PaymentType { get; set; }
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public long? UpdatedBy { get; set; }

    // Navigation properties
    public virtual Job? Job { get; set; }
}
