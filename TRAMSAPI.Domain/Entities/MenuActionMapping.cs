using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

/// <summary>
/// Links actions to menu items.
/// </summary>
public class MenuActionMapping : ISoftDeletable
{
    public long MenuActionMappingId { get; set; }
    public long MenuId { get; set; }
    public long ActionId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    // Navigation properties
    public virtual MenuMaster? Menu { get; set; }
    public virtual ActionMaster? Action { get; set; }
}
