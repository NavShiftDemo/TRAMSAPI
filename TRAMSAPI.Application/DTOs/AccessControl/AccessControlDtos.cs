using System.ComponentModel.DataAnnotations;
using TRAMSAPI.Application.DTOs.Common;

namespace TRAMSAPI.Application.DTOs.AccessControl;

public class ActionMasterDto
{
    public long ActionId { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateActionRequest
{
    [Required, MaxLength(100)]
    public string ActionName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateActionRequest
{
    [Required, MaxLength(100)]
    public string ActionName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class MenuActionMappingDto
{
    public long MenuActionMappingId { get; set; }
    public long MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuKey { get; set; }
    public long? ParentMenuId { get; set; }
    public long ActionId { get; set; }
    public string? ActionName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateMenuActionRequest
{
    [Range(1, long.MaxValue)]
    public long MenuId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ActionId { get; set; }

    public List<long>? ActionIds { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateMenuActionRequest
{
    [Range(1, long.MaxValue)]
    public long? MenuId { get; set; }

    [Range(1, long.MaxValue)]
    public long? ActionId { get; set; }

    public List<long>? ActionIds { get; set; }

    public bool IsActive { get; set; } = true;
}

public class SyncMenuActionsRequest
{
    [Range(1, long.MaxValue)]
    public long MenuId { get; set; }

    public List<long> ActionIds { get; set; } = new();

    public bool IsActive { get; set; } = true;
}

public class AccessPermissionFilterDto : PaginationFilterDto
{
    public long? RoleId { get; set; }
    public long? UserId { get; set; }
    public long? MenuId { get; set; }
    public long? ActionId { get; set; }
}

public class AccessPermissionDto
{
    public long AccessPermissionId { get; set; }
    public long TenantId { get; set; }
    public long? RoleId { get; set; }
    public string? RoleName { get; set; }
    public long? UserId { get; set; }
    public string? UserName { get; set; }
    public long? MenuId { get; set; }
    public string? MenuName { get; set; }
    public string? MenuKey { get; set; }
    public long ActionId { get; set; }
    public string? ActionName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAccessPermissionRequest
{
    public long TenantId { get; set; }
    public long? RoleId { get; set; }
    public long? UserId { get; set; }

    [Range(1, long.MaxValue)]
    public long? MenuId { get; set; }

    [Range(1, long.MaxValue)]
    public long ActionId { get; set; }

    public bool IsActive { get; set; } = true;
}

public class PermissionMenuActionItemDto
{
    [Range(1, long.MaxValue)]
    public long MenuId { get; set; }

    [Range(1, long.MaxValue)]
    public long ActionId { get; set; }
}

public class SyncPermissionsRequest
{
    public long TenantId { get; set; }
    public long? RoleId { get; set; }
    public long? UserId { get; set; }
    public List<long> ActionIds { get; set; } = new();
    public List<PermissionMenuActionItemDto>? Permissions { get; set; }
}

public class PermissionMatrixActionDto
{
    public long ActionId { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class PermissionMatrixMenuDto
{
    public long MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string MenuKey { get; set; } = string.Empty;
    public long? ParentMenuId { get; set; }
    public string? ParentMenuName { get; set; }
    public bool IsSystemMenu { get; set; }
    public int DisplayOrder { get; set; }
    public List<PermissionMatrixActionDto> Actions { get; set; } = new();
}
