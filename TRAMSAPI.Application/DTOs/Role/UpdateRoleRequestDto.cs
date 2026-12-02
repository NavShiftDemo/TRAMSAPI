namespace TRAMSAPI.Application.DTOs.Role;

public class UpdateRoleRequestDto
{
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
