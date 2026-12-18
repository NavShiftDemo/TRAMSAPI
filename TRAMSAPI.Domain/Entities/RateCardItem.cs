using TRAMSAPI.Domain.Common;
using TRAMSAPI.Domain.Enums;

namespace TRAMSAPI.Domain.Entities;

public class RateCardItem : ISoftDeletable
{
    public long RateCardItemId { get; set; }
    public long TenantId { get; set; }
    public long RateCardId { get; set; }
    public ChargeType ChargeType { get; set; }
    public UnitsType UnitType { get; set; }
    public decimal UnitRate { get; set; }
    public decimal? MinUnits { get; set; } = 0m;
    public bool IsMandatory { get; set; } = true;
    public bool IsDelete { get; set; } = false;

    // Navigation properties
    public virtual RateCard? RateCard { get; set; }
}
