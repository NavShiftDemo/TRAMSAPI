namespace TRAMSAPI.Application.DTOs.Menu;

public class MenuResponseDto
{
    public long MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public string MenuKey { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
