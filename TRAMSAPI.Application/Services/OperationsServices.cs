using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Operations;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;

namespace TRAMSAPI.Application.Services;

public class RateCardService : BaseService, IRateCardService
{
    private readonly IOperationsRepository _repo;

    public RateCardService(IOperationsRepository repo, ILogger<RateCardService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<RateCardDto>>> GetAllAsync(long tenantId, RateCardFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedRateCardsAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<RateCardDto>>.Ok(
                PagedResultDto<RateCardDto>.Create(items.Select(MapRateCard).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving rate cards");

    public Task<ServiceResult<RateCardDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<RateCardDto>.NotFound($"Rate card {id} not found.")
                : ServiceResult<RateCardDto>.Ok(MapRateCard(entity));
        }, $"retrieving rate card {id}");

    public Task<ServiceResult<RateCardDto>> CreateAsync(long tenantId, long actorUserId, CreateRateCardRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (await ValidateTargetsAsync(tenantId, request.VehicleId, request.ImplementAssetId, ct) is { } validationError)
                return validationError;

            var entity = new RateCard
            {
                TenantId = tenantId,
                VehicleId = request.VehicleId,
                ImplementAssetId = request.ImplementAssetId,
                CalculationType_1 = request.CalculationType_1,
                CalculationType_2 = request.CalculationType_2,
                Amount = request.Amount,
                Description = NormalizeOptional(request.Description),
                WaitingTimeCharge = request.WaitingTimeCharge,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddRateCardAsync(entity, ct);
            return ServiceResult<RateCardDto>.Created(MapRateCard(created), "Rate card created successfully.");
        }, "creating rate card");

    public Task<ServiceResult<RateCardDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateRateCardRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<RateCardDto>.NotFound($"Rate card {id} not found.");

            if (await ValidateTargetsAsync(tenantId, request.VehicleId, request.ImplementAssetId, ct) is { } validationError)
                return validationError;

            entity.VehicleId = request.VehicleId;
            entity.ImplementAssetId = request.ImplementAssetId;
            entity.CalculationType_1 = request.CalculationType_1;
            entity.CalculationType_2 = request.CalculationType_2;
            entity.Amount = request.Amount;
            entity.Description = NormalizeOptional(request.Description);
            entity.WaitingTimeCharge = request.WaitingTimeCharge;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = actorUserId;

            await _repo.UpdateRateCardAsync(entity, ct);
            var reloaded = await _repo.GetRateCardByIdAsync(tenantId, id, ct) ?? entity;
            return ServiceResult<RateCardDto>.Ok(MapRateCard(reloaded), "Rate card updated successfully.");
        }, $"updating rate card {id}");

    private async Task<ServiceResult<RateCardDto>?> ValidateTargetsAsync(
        long tenantId,
        long? vehicleId,
        long? implementAssetId,
        CancellationToken ct)
    {
        if (!vehicleId.HasValue && !implementAssetId.HasValue)
            return ServiceResult<RateCardDto>.BadRequest("Either VehicleId or ImplementAssetId must be provided.");

        if (vehicleId.HasValue && !await _repo.VehicleExistsAsync(tenantId, vehicleId.Value, ct))
            return ServiceResult<RateCardDto>.NotFound($"Vehicle {vehicleId.Value} not found.");

        if (implementAssetId.HasValue && !await _repo.ImplementAssetExistsAsync(tenantId, implementAssetId.Value, ct))
            return ServiceResult<RateCardDto>.NotFound($"Implement asset {implementAssetId.Value} not found.");

        return null;
    }

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Rate card {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateRateCardAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Rate card deleted successfully.");
        }, $"deleting rate card {id}");

    private static RateCardDto MapRateCard(RateCard r) => new()
    {
        RateCardId = r.RateCardId,
        TenantId = r.TenantId,
        VehicleId = r.VehicleId,
        VehicleNumber = r.Vehicle?.VehicleNumber,
        ImplementAssetId = r.ImplementAssetId,
        ImplementCode = r.ImplementAsset?.ImplementCode,
        CalculationType_1 = r.CalculationType_1,
        CalculationType_2 = r.CalculationType_2,
        Amount = r.Amount,
        Description = r.Description,
        WaitingTimeCharge = r.WaitingTimeCharge,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}

public class JobService : BaseService, IJobService
{
    private readonly IOperationsRepository _repo;

    public JobService(IOperationsRepository repo, ILogger<JobService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<JobDto>>> GetAllAsync(long tenantId, JobFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate > filter.ToDate)
                return ServiceResult<PagedResultDto<JobDto>>.BadRequest("FromDate cannot be later than ToDate.");

            var (items, total) = await _repo.GetPagedJobsAsync(tenantId, filter, ct);
            var customerNames = await _repo.GetCustomerNamesAsync(
                tenantId,
                items.Select(j => j.CustomerId).ToList(),
                ct);

            var dtos = items
                .Select(j => MapJob(j, customerNames.GetValueOrDefault(j.CustomerId)))
                .ToList();

            return ServiceResult<PagedResultDto<JobDto>>.Ok(
                PagedResultDto<JobDto>.Create(dtos, total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving jobs", ct);

    public Task<ServiceResult<JobDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<JobDto>.NotFound($"Job {id} not found.");

            var customerNames = await _repo.GetCustomerNamesAsync(tenantId, [entity.CustomerId], ct);
            return ServiceResult<JobDto>.Ok(MapJob(entity, customerNames.GetValueOrDefault(entity.CustomerId)));
        }, $"retrieving job {id}", ct);

    public Task<ServiceResult<PagedResultDto<CustomerDropdownDto>>> GetCustomersAsync(
        long tenantId,
        PaginationFilterDto filter,
        CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedCustomersAsync(tenantId, filter, ct);
            var dtos = items.Select(u => new CustomerDropdownDto
            {
                UserId = u.UserId,
                Name = u.Name,
                Email = u.Email,
                PhoneNo = u.PhoneNo
            }).ToList();

            return ServiceResult<PagedResultDto<CustomerDropdownDto>>.Ok(
                PagedResultDto<CustomerDropdownDto>.Create(dtos, total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving customer users", ct);

    public Task<ServiceResult<JobDto>> CreateAsync(long tenantId, long actorUserId, CreateJobRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (request.To.HasValue && request.To.Value < request.From)
                return ServiceResult<JobDto>.BadRequest("Ending reading (To) cannot be less than starting reading (From).");

            if (!await _repo.VehicleExistsAsync(tenantId, request.VehicleId, ct))
                return ServiceResult<JobDto>.NotFound($"Vehicle {request.VehicleId} not found.");

            if (!await _repo.UserExistsAsync(tenantId, request.DriverId, ct))
                return ServiceResult<JobDto>.NotFound($"Driver user {request.DriverId} not found.");

            if (!await _repo.CustomerExistsAsync(tenantId, request.CustomerId, ct))
                return ServiceResult<JobDto>.NotFound($"Customer user {request.CustomerId} not found or does not have an active Customer/Client role.");

            var jobKey = string.IsNullOrWhiteSpace(request.JobKey)
                ? $"JOB-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}"
                : request.JobKey.Trim().ToUpperInvariant();

            if (await _repo.JobKeyExistsAsync(tenantId, jobKey, ct: ct))
                return ServiceResult<JobDto>.Conflict($"Job key '{jobKey}' already exists.");

            var entity = new Job
            {
                TenantId = tenantId,
                VehicleId = request.VehicleId,
                DriverId = request.DriverId,
                CustomerId = request.CustomerId,
                From = request.From,
                To = request.To,
                AdditionalDetails = request.AdditionalDetails,
                TotalAmount = request.TotalAmount,
                JobKey = jobKey,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddJobAsync(entity, ct);
            var customerNames = await _repo.GetCustomerNamesAsync(tenantId, [created.CustomerId], ct);
            var mapped = MapJob(created, customerNames.GetValueOrDefault(created.CustomerId));
            var vehicleLabel = string.IsNullOrWhiteSpace(mapped.VehicleNumber)
                ? $"Vehicle #{mapped.VehicleId}"
                : mapped.VehicleNumber;
            var driverLabel = string.IsNullOrWhiteSpace(mapped.DriverName)
                ? $"Driver #{mapped.DriverId}"
                : mapped.DriverName;
            var customerLabel = string.IsNullOrWhiteSpace(mapped.CustomerName)
                ? $"Client #{mapped.CustomerId}"
                : mapped.CustomerName;

            return ServiceResult<JobDto>.Created(
                mapped,
                $"Job {mapped.JobKey} created for {vehicleLabel} (Driver: {driverLabel}, Client: {customerLabel}).");
        }, "creating job", ct);

    public Task<ServiceResult<JobDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateJobRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (request.To.HasValue && request.To.Value < request.From)
                return ServiceResult<JobDto>.BadRequest("Ending reading (To) cannot be less than starting reading (From).");

            var entity = await _repo.GetJobByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<JobDto>.NotFound($"Job {id} not found.");

            if (!await _repo.VehicleExistsAsync(tenantId, request.VehicleId, ct))
                return ServiceResult<JobDto>.NotFound($"Vehicle {request.VehicleId} not found.");

            if (!await _repo.UserExistsAsync(tenantId, request.DriverId, ct))
                return ServiceResult<JobDto>.NotFound($"Driver user {request.DriverId} not found.");

            if (!await _repo.CustomerExistsAsync(tenantId, request.CustomerId, ct))
                return ServiceResult<JobDto>.NotFound($"Customer user {request.CustomerId} not found or does not have an active Customer/Client role.");

            entity.VehicleId = request.VehicleId;
            entity.DriverId = request.DriverId;
            entity.CustomerId = request.CustomerId;
            entity.From = request.From;
            entity.To = request.To;
            entity.AdditionalDetails = request.AdditionalDetails;
            entity.TotalAmount = request.TotalAmount;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = actorUserId;

            await _repo.UpdateJobAsync(entity, ct);
            var reloaded = await _repo.GetJobByIdAsync(tenantId, id, ct) ?? entity;
            var customerNames = await _repo.GetCustomerNamesAsync(tenantId, [reloaded.CustomerId], ct);
            return ServiceResult<JobDto>.Ok(
                MapJob(reloaded, customerNames.GetValueOrDefault(reloaded.CustomerId)),
                "Job updated successfully.");
        }, $"updating job {id}", ct);

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Job {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateJobAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Job deleted successfully.");
        }, $"deleting job {id}", ct);

    private static JobDto MapJob(Job j, string? customerName = null) => new()
    {
        JobId = j.JobId,
        TenantId = j.TenantId,
        VehicleId = j.VehicleId,
        VehicleNumber = j.Vehicle?.VehicleNumber,
        DriverId = j.DriverId,
        DriverName = j.Driver?.Name,
        CustomerId = j.CustomerId,
        CustomerName = customerName,
        From = j.From,
        To = j.To,
        AdditionalDetails = j.AdditionalDetails,
        TotalAmount = j.TotalAmount,
        WaitingTotalAmount = j.AdditionalJobs.Sum(a => a.Amount),
        JobKey = j.JobKey,
        CreatedAt = j.CreatedAt,
        UpdatedAt = j.UpdatedAt
    };
}

public class AdditionalJobService : BaseService, IAdditionalJobService
{
    private readonly IOperationsRepository _repo;

    public AdditionalJobService(IOperationsRepository repo, ILogger<AdditionalJobService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<AdditionalJobDto>>> GetAllAsync(long tenantId, long? jobId, PaginationFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedAdditionalJobsAsync(tenantId, jobId, filter, ct);
            return ServiceResult<PagedResultDto<AdditionalJobDto>>.Ok(
                PagedResultDto<AdditionalJobDto>.Create(items.Select(MapWaiting).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving waiting charges");

    public Task<ServiceResult<AdditionalJobDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetAdditionalJobByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<AdditionalJobDto>.NotFound($"Additional job entry {id} not found.")
                : ServiceResult<AdditionalJobDto>.Ok(MapWaiting(entity));
        }, $"retrieving additional job entry {id}");

    public Task<ServiceResult<AdditionalJobDto>> CreateAsync(long tenantId, long actorUserId, CreateAdditionalJobRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (request.WaitingEndTime < request.WaitingStartTime)
                return ServiceResult<AdditionalJobDto>.BadRequest("WaitingEndTime cannot be earlier than WaitingStartTime.");

            if (await _repo.GetJobByIdAsync(tenantId, request.JobId, ct) == null)
                return ServiceResult<AdditionalJobDto>.NotFound($"Job {request.JobId} not found.");

            var entity = new AdditionalJob
            {
                TenantId = tenantId,
                JobId = request.JobId,
                WaitingStartTime = request.WaitingStartTime.ToUniversalTime(),
                WaitingEndTime = request.WaitingEndTime.ToUniversalTime(),
                Amount = request.Amount,
                Reason = NormalizeOptional(request.Reason),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddAdditionalJobAsync(entity, ct);
            return ServiceResult<AdditionalJobDto>.Created(MapWaiting(created), "Waiting time entry added successfully.");
        }, "creating additional job entry");

    public Task<ServiceResult<AdditionalJobDto>> UpdateAsync(long tenantId, long id, UpdateAdditionalJobRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (request.WaitingEndTime < request.WaitingStartTime)
                return ServiceResult<AdditionalJobDto>.BadRequest("WaitingEndTime cannot be earlier than WaitingStartTime.");

            var entity = await _repo.GetAdditionalJobByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<AdditionalJobDto>.NotFound($"Additional job entry {id} not found.");

            entity.WaitingStartTime = request.WaitingStartTime.ToUniversalTime();
            entity.WaitingEndTime = request.WaitingEndTime.ToUniversalTime();
            entity.Amount = request.Amount;
            entity.Reason = NormalizeOptional(request.Reason);

            await _repo.UpdateAdditionalJobAsync(entity, ct);
            return ServiceResult<AdditionalJobDto>.Ok(MapWaiting(entity), "Waiting time entry updated successfully.");
        }, $"updating additional job entry {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetAdditionalJobByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Additional job entry {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateAdditionalJobAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Waiting time entry deleted successfully.");
        }, $"deleting additional job entry {id}");

    private static AdditionalJobDto MapWaiting(AdditionalJob a) => new()
    {
        WaitingId = a.WaitingId,
        TenantId = a.TenantId,
        JobId = a.JobId,
        JobKey = a.Job?.JobKey,
        WaitingStartTime = a.WaitingStartTime,
        WaitingEndTime = a.WaitingEndTime,
        Amount = a.Amount,
        Reason = a.Reason,
        CreatedAt = a.CreatedAt
    };
}

public class JobPaymentService : BaseService, IJobPaymentService
{
    private readonly IOperationsRepository _repo;

    public JobPaymentService(IOperationsRepository repo, ILogger<JobPaymentService> logger) : base(logger)
    {
        _repo = repo;
    }

    public Task<ServiceResult<PagedResultDto<JobPaymentDto>>> GetAllAsync(long tenantId, JobPaymentFilterDto filter, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var (items, total) = await _repo.GetPagedJobPaymentsAsync(tenantId, filter, ct);
            return ServiceResult<PagedResultDto<JobPaymentDto>>.Ok(
                PagedResultDto<JobPaymentDto>.Create(items.Select(MapPayment).ToList(), total, filter.NormalizedPageNumber, filter.NormalizedPageSize));
        }, "retrieving job payments");

    public Task<ServiceResult<JobPaymentDto>> GetByIdAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobPaymentByIdAsync(tenantId, id, ct);
            return entity == null
                ? ServiceResult<JobPaymentDto>.NotFound($"Job payment {id} not found.")
                : ServiceResult<JobPaymentDto>.Ok(MapPayment(entity));
        }, $"retrieving job payment {id}");

    public Task<ServiceResult<JobPaymentDto>> CreateAsync(long tenantId, long actorUserId, CreateJobPaymentRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var jobKey = request.JobKey.Trim().ToUpperInvariant();
            if (!await _repo.JobKeyExistsAsync(tenantId, jobKey, ct: ct))
                return ServiceResult<JobPaymentDto>.NotFound($"Job with key '{jobKey}' not found.");

            var entity = new JobPayment
            {
                TenantId = tenantId,
                JobKey = jobKey,
                CollectedAmount = request.CollectedAmount,
                Discount = request.Discount,
                SettlementStatus = request.SettlementStatus,
                PaymentType = NormalizeOptional(request.PaymentType),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddJobPaymentAsync(entity, ct);
            return ServiceResult<JobPaymentDto>.Created(MapPayment(created), "Job payment recorded successfully.");
        }, "recording job payment");

    public Task<ServiceResult<JobPaymentDto>> UpdateAsync(long tenantId, long id, long actorUserId, UpdateJobPaymentRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobPaymentByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<JobPaymentDto>.NotFound($"Job payment {id} not found.");

            var jobKey = request.JobKey.Trim().ToUpperInvariant();
            if (!await _repo.JobKeyExistsAsync(tenantId, jobKey, ct: ct))
                return ServiceResult<JobPaymentDto>.NotFound($"Job with key '{jobKey}' not found.");

            entity.JobKey = jobKey;
            entity.CollectedAmount = request.CollectedAmount;
            entity.Discount = request.Discount;
            entity.SettlementStatus = request.SettlementStatus;
            entity.PaymentType = NormalizeOptional(request.PaymentType);
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = actorUserId;

            await _repo.UpdateJobPaymentAsync(entity, ct);
            return ServiceResult<JobPaymentDto>.Ok(MapPayment(entity), "Job payment updated successfully.");
        }, $"updating job payment {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobPaymentByIdAsync(tenantId, id, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Job payment {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateJobPaymentAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Job payment deleted successfully.");
        }, $"deleting job payment {id}");

    private static JobPaymentDto MapPayment(JobPayment p) => new()
    {
        JobPaymentId = p.JobPaymentId,
        TenantId = p.TenantId,
        JobKey = p.JobKey,
        CollectedAmount = p.CollectedAmount,
        Discount = p.Discount,
        SettlementStatus = p.SettlementStatus,
        PaymentType = p.PaymentType,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt
    };
}
