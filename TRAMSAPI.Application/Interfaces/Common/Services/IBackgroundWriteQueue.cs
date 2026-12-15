using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

/// <summary>
/// Queues non-blocking background persistence for audit logs and authentication history.
/// </summary>
public interface IBackgroundWriteQueue
{
    void EnqueueDataAudits(IReadOnlyList<DataAudit> audits);
    void EnqueueLoginHistory(UserLoginHistory history);
}
