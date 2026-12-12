using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Operations;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Interfaces;

public interface IOperationsRepository
{
    // RateCards
    Task<(IReadOnlyList<RateCard> Items, int TotalCount)> GetPagedRateCardsAsync(long tenantId, RateCardFilterDto filter, CancellationToken ct = default);
    Task<RateCard?> GetRateCardByIdAsync(long tenantId, long id, bool asNoTracking = false, CancellationToken ct = default);
    Task<RateCard> AddRateCardAsync(RateCard entity, CancellationToken ct = default);
    Task UpdateRateCardAsync(RateCard entity, CancellationToken ct = default);

    // Jobs
    Task<(IReadOnlyList<Job> Items, int TotalCount)> GetPagedJobsAsync(long tenantId, JobFilterDto filter, CancellationToken ct = default);
    Task<Job?> GetJobByIdAsync(long tenantId, long id, bool asNoTracking = false, CancellationToken ct = default);
    Task<bool> JobKeyExistsAsync(long tenantId, string jobKey, long? excludeJobId = null, CancellationToken ct = default);
    Task<Job> AddJobAsync(Job entity, CancellationToken ct = default);
    Task UpdateJobAsync(Job entity, CancellationToken ct = default);
    Task<(IReadOnlyList<User> Items, int TotalCount)> GetPagedCustomersAsync(long tenantId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<Dictionary<long, string>> GetCustomerNamesAsync(long tenantId, IReadOnlyCollection<long> customerIds, CancellationToken ct = default);

    // AdditionalJobs (Waiting Time)
    Task<(IReadOnlyList<AdditionalJob> Items, int TotalCount)> GetPagedAdditionalJobsAsync(long tenantId, long? jobId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<AdditionalJob?> GetAdditionalJobByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<AdditionalJob> AddAdditionalJobAsync(AdditionalJob entity, CancellationToken ct = default);
    Task UpdateAdditionalJobAsync(AdditionalJob entity, CancellationToken ct = default);

    // JobPayments
    Task<(IReadOnlyList<JobPayment> Items, int TotalCount)> GetPagedJobPaymentsAsync(long tenantId, JobPaymentFilterDto filter, CancellationToken ct = default);
    Task<JobPayment?> GetJobPaymentByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<JobPayment> AddJobPaymentAsync(JobPayment entity, CancellationToken ct = default);
    Task UpdateJobPaymentAsync(JobPayment entity, CancellationToken ct = default);

    // Reference Checks & Setup Lookups
    Task<Vehicle?> GetVehicleByIdAsync(long tenantId, long vehicleId, CancellationToken ct = default);
    Task<ImplementAsset?> GetImplementAssetByIdAsync(long tenantId, long implementAssetId, CancellationToken ct = default);
    Task<bool> IsImplementCompatibleWithVehicleAsync(long tenantId, long implementAssetId, long vehicleTypeId, CancellationToken ct = default);
    Task<IReadOnlyList<JobImplementOptionDto>> GetCompatibleImplementsAsync(long tenantId, long vehicleTypeId, CancellationToken ct = default);
    Task<IReadOnlyList<RateCard>> GetRateCardsForTargetAsync(long tenantId, long? vehicleId, long? implementAssetId, CancellationToken ct = default);
    Task<decimal?> GetLastJobEndReadingAsync(long tenantId, long vehicleId, long? implementAssetId, CancellationToken ct = default);
    Task UpdateVehicleKilometersIfHigherAsync(long tenantId, long vehicleId, decimal kilometers, CancellationToken ct = default);
    Task<bool> VehicleExistsAsync(long tenantId, long vehicleId, CancellationToken ct = default);
    Task<bool> ImplementAssetExistsAsync(long tenantId, long implementAssetId, CancellationToken ct = default);
    Task<bool> DriverUserExistsAsync(long tenantId, long driverUserId, CancellationToken ct = default);
    Task<bool> UserExistsAsync(long tenantId, long userId, CancellationToken ct = default);
    Task<bool> CustomerExistsAsync(long tenantId, long customerId, CancellationToken ct = default);
}

public interface IRateCardService
{
    Task<ServiceResult<PagedResultDto<RateCardDto>>> GetAllAsync(long tenantId, RateCardFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<RateCardDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<RateCardDto>> CreateAsync(long tenantId, long actorUserId, CreateRateCardRequest request, CancellationToken ct = default);
    Task<ServiceResult<RateCardDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateRateCardRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface IJobService
{
    Task<ServiceResult<PagedResultDto<JobDto>>> GetAllAsync(long tenantId, JobFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<JobDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<JobVehicleSetupDto>> GetVehicleSetupAsync(long tenantId, long vehicleId, long? implementAssetId = null, CancellationToken ct = default);
    Task<ServiceResult<PagedResultDto<CustomerDropdownDto>>> GetCustomersAsync(long tenantId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<JobDto>> CreateAsync(long tenantId, long actorUserId, CreateJobRequest request, CancellationToken ct = default);
    Task<ServiceResult<JobDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateJobRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface IAdditionalJobService
{
    Task<ServiceResult<PagedResultDto<AdditionalJobDto>>> GetAllAsync(long tenantId, long? jobId, PaginationFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<AdditionalJobDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<AdditionalJobDto>> CreateAsync(long tenantId, long actorUserId, CreateAdditionalJobRequest request, CancellationToken ct = default);
    Task<ServiceResult<AdditionalJobDto>> UpdateAsync(long tenantId, long id, UpdateAdditionalJobRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}

public interface IJobPaymentService
{
    Task<ServiceResult<PagedResultDto<JobPaymentDto>>> GetAllAsync(long tenantId, JobPaymentFilterDto filter, CancellationToken ct = default);
    Task<ServiceResult<JobPaymentDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default);
    Task<ServiceResult<JobPaymentDto>> CreateAsync(long tenantId, long actorUserId, CreateJobPaymentRequest request, CancellationToken ct = default);
    Task<ServiceResult<JobPaymentDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateJobPaymentRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default);
}
