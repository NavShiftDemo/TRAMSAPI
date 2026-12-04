using TRAMSAPI.Domain.Common;

namespace TRAMSAPI.Domain.Entities;

public class AccountNumber : ISoftDeletable
{
    public long AccountId { get; set; }
    public long TenantId { get; set; }
    public long UserId { get; set; }
    public string AccountNo { get; set; } = string.Empty;
    public int Nonencrypted { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string IFSC { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public bool IsDelete { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }

    // Navigation properties
    public virtual User? User { get; set; }
}
