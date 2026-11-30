namespace TRAMSAPI.Domain.Common;

/// <summary>
/// Marks domain entities that support soft deletion via the is_delete flag.
/// </summary>
public interface ISoftDeletable
{
    bool IsDelete { get; set; }
}
