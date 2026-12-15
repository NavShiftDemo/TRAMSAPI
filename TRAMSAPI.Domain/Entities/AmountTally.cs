using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class AmountTally : ISoftDeletable
{
    public long AmountTallyId { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    public long? JobCrewId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal? Incentive { get; set; }
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    // Navigation properties
    public virtual User? User { get; set; }
    public virtual JobCrewAssignment? JobCrewAssignment { get; set; }
}
