using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

/// <summary>
/// Global catalogue of application menus shown in the client's UI.
/// </summary>
public class MenuMaster : ISoftDeletable
{
    public long MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string MenuKey { get; set; } = string.Empty;
    public long? ParentMenuId { get; set; }
    public bool IsSystemMenu { get; set; } = false;
    public int DisplayOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    // Navigation properties
    public virtual MenuMaster? ParentMenu { get; set; }
    public virtual ICollection<MenuMaster> SubMenus { get; set; } = new List<MenuMaster>();
    public virtual ICollection<MenuActionMapping> MenuActionMappings { get; set; } = new List<MenuActionMapping>();
    public virtual ICollection<AccessPermissionMapping> AccessPermissionMappings { get; set; } = new List<AccessPermissionMapping>();
}
