using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

/// <summary>
/// Data access contract for <see cref="MaintenanceType"/> entities.
/// </summary>
public interface IMaintenanceTypeRepository
{
    Task<IReadOnlyList<MaintenanceType>> GetAllAsync(long? tenantId = null, bool? isActive = null, CancellationToken cancellationToken = default);
    Task<MaintenanceType?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<bool> TenantExistsAsync(long tenantId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(long tenantId, string maintenanceName, long? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasMaintenanceRecordsAsync(long maintenanceTypeId, CancellationToken cancellationToken = default);
    Task<MaintenanceType> AddAsync(MaintenanceType entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(MaintenanceType entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(MaintenanceType entity, CancellationToken cancellationToken = default);
}
