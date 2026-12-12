using Microsoft.Extensions.Logging;
using TRAMSAPI.Application.DTOs.Common;
using TRAMSAPI.Application.DTOs.Operations;
using TRAMSAPI.Application.Interfaces;
using TRAMSAPI.Domain.Entities;
using TRAMSAPI.Domain.Enums;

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
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, asNoTracking: true, ct);
            return entity == null
                ? ServiceResult<RateCardDto>.NotFound($"Rate card {id} not found.")
                : ServiceResult<RateCardDto>.Ok(MapRateCard(entity));
        }, $"retrieving rate card {id}");

    public Task<ServiceResult<RateCardDto>> CreateAsync(long tenantId, long actorUserId, CreateRateCardRequest request, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            if (await ValidateRateCardTargetAsync(tenantId, request.VehicleId, request.ImplementAssetId, ct) is { } validationError)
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
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, asNoTracking: false, ct);
            if (entity == null)
                return ServiceResult<RateCardDto>.NotFound($"Rate card {id} not found.");

            if (await ValidateRateCardTargetAsync(tenantId, request.VehicleId, request.ImplementAssetId, ct) is { } validationError)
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
            var reloaded = await _repo.GetRateCardByIdAsync(tenantId, id, asNoTracking: true, ct) ?? entity;
            return ServiceResult<RateCardDto>.Ok(MapRateCard(reloaded), "Rate card updated successfully.");
        }, $"updating rate card {id}");

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetRateCardByIdAsync(tenantId, id, asNoTracking: false, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Rate card {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateRateCardAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Rate card deleted successfully.");
        }, $"deleting rate card {id}");

    private async Task<ServiceResult<RateCardDto>?> ValidateRateCardTargetAsync(
        long tenantId,
        long? vehicleId,
        long? implementAssetId,
        CancellationToken ct)
    {
        var hasVehicle = vehicleId.HasValue;
        var hasImplement = implementAssetId.HasValue;

        if (!hasVehicle && !hasImplement)
            return ServiceResult<RateCardDto>.BadRequest("Select either a Vehicle or an Implement Asset.");

        if (hasVehicle && hasImplement)
            return ServiceResult<RateCardDto>.BadRequest("A Rate Card applies either to a Vehicle or to an Implement Asset, not both.");

        if (hasVehicle && !await _repo.VehicleExistsAsync(tenantId, vehicleId!.Value, ct))
            return ServiceResult<RateCardDto>.NotFound($"Vehicle {vehicleId.Value} not found.");

        if (hasImplement && !await _repo.ImplementAssetExistsAsync(tenantId, implementAssetId!.Value, ct))
            return ServiceResult<RateCardDto>.NotFound($"Implement asset {implementAssetId.Value} not found.");

        return null;
    }

    internal static RateCardDto MapRateCard(RateCard r) => new()
    {
        RateCardId = r.RateCardId,
        TenantId = r.TenantId,
        VehicleId = r.VehicleId,
        VehicleNumber = r.Vehicle?.VehicleNumber,
        ImplementAssetId = r.ImplementAssetId,
        ImplementCode = r.ImplementAsset?.ImplementCode,
        ImplementName = r.ImplementAsset?.Name,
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
            var entity = await _repo.GetJobByIdAsync(tenantId, id, asNoTracking: true, ct);
            if (entity == null)
                return ServiceResult<JobDto>.NotFound($"Job {id} not found.");

            var customerNames = await _repo.GetCustomerNamesAsync(tenantId, [entity.CustomerId], ct);
            return ServiceResult<JobDto>.Ok(MapJob(entity, customerNames.GetValueOrDefault(entity.CustomerId)));
        }, $"retrieving job {id}", ct);

    public Task<ServiceResult<JobVehicleSetupDto>> GetVehicleSetupAsync(
        long tenantId,
        long vehicleId,
        long? implementAssetId = null,
        CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var vehicle = await _repo.GetVehicleByIdAsync(tenantId, vehicleId, ct);
            if (vehicle == null)
                return ServiceResult<JobVehicleSetupDto>.NotFound($"Vehicle {vehicleId} not found.");

            IReadOnlyList<JobImplementOptionDto> implements = Array.Empty<JobImplementOptionDto>();
            IReadOnlyList<RateCard> rateCards = Array.Empty<RateCard>();

            if (vehicle.IsImplement)
            {
                implements = await _repo.GetCompatibleImplementsAsync(tenantId, vehicle.VehicleTypeId, ct);

                if (implementAssetId.HasValue)
                {
                    var asset = await _repo.GetImplementAssetByIdAsync(tenantId, implementAssetId.Value, ct);
                    if (asset == null)
                        return ServiceResult<JobVehicleSetupDto>.NotFound($"Implement asset {implementAssetId.Value} not found.");

                    if (!await _repo.IsImplementCompatibleWithVehicleAsync(tenantId, implementAssetId.Value, vehicle.VehicleTypeId, ct))
                        return ServiceResult<JobVehicleSetupDto>.BadRequest("Selected implement is not compatible with the chosen vehicle type.");

                    rateCards = await _repo.GetRateCardsForTargetAsync(tenantId, vehicleId: null, implementAssetId: implementAssetId.Value, ct);
                }
            }
            else
            {
                if (implementAssetId.HasValue)
                    return ServiceResult<JobVehicleSetupDto>.BadRequest("Selected vehicle does not use implements.");

                rateCards = await _repo.GetRateCardsForTargetAsync(tenantId, vehicleId: vehicleId, implementAssetId: null, ct);
            }

            var lastEndReading = await _repo.GetLastJobEndReadingAsync(tenantId, vehicleId, implementAssetId, ct);

            return ServiceResult<JobVehicleSetupDto>.Ok(new JobVehicleSetupDto
            {
                VehicleId = vehicle.VehicleId,
                VehicleNumber = vehicle.VehicleNumber,
                VehicleTypeId = vehicle.VehicleTypeId,
                IsImplement = vehicle.IsImplement,
                CurrentKilometers = vehicle.CurrentKilometers,
                LastEndReading = lastEndReading,
                SelectedImplementAssetId = implementAssetId,
                Implements = implements,
                RateCards = rateCards.Select(RateCardService.MapRateCard).ToList()
            });
        }, "retrieving vehicle job setup", ct);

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
            var (error, resolvedRateCardId, resolvedUnitType) = await ValidateAndResolveJobInputAsync(
                tenantId,
                request.VehicleId,
                request.ImplementAssetId,
                request.RateCardId,
                request.UnitType,
                request.DriverId,
                request.CustomerId,
                request.From,
                request.To,
                existingVehicleId: null,
                existingImplementId: null,
                existingDriverId: null,
                ct);

            if (error != null)
                return error;

            var entity = new Job
            {
                TenantId = tenantId,
                VehicleId = request.VehicleId,
                ImplementAssetId = request.ImplementAssetId,
                RateCardId = resolvedRateCardId,
                UnitType = resolvedUnitType,
                DriverId = request.DriverId,
                CustomerId = request.CustomerId,
                From = request.From,
                To = request.To,
                AdditionalDetails = request.AdditionalDetails,
                TotalAmount = request.TotalAmount,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actorUserId
            };

            var created = await _repo.AddJobAsync(entity, ct);

            if (resolvedUnitType == UnitsType.Kilometers && request.To.HasValue)
                await _repo.UpdateVehicleKilometersIfHigherAsync(tenantId, request.VehicleId, request.To.Value, ct);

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
            var entity = await _repo.GetJobByIdAsync(tenantId, id, asNoTracking: false, ct);
            if (entity == null)
                return ServiceResult<JobDto>.NotFound($"Job {id} not found.");

            var (error, resolvedRateCardId, resolvedUnitType) = await ValidateAndResolveJobInputAsync(
                tenantId,
                request.VehicleId,
                request.ImplementAssetId,
                request.RateCardId,
                request.UnitType,
                request.DriverId,
                request.CustomerId,
                request.From,
                request.To,
                existingVehicleId: entity.VehicleId,
                existingImplementId: entity.ImplementAssetId,
                existingDriverId: entity.DriverId,
                ct);

            if (error != null)
                return error;

            entity.VehicleId = request.VehicleId;
            entity.ImplementAssetId = request.ImplementAssetId;
            entity.RateCardId = resolvedRateCardId;
            entity.UnitType = resolvedUnitType;
            entity.DriverId = request.DriverId;
            entity.CustomerId = request.CustomerId;
            entity.From = request.From;
            entity.To = request.To;
            entity.AdditionalDetails = request.AdditionalDetails;
            entity.TotalAmount = request.TotalAmount;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = actorUserId;

            await _repo.UpdateJobAsync(entity, ct);

            if (resolvedUnitType == UnitsType.Kilometers && request.To.HasValue)
                await _repo.UpdateVehicleKilometersIfHigherAsync(tenantId, request.VehicleId, request.To.Value, ct);

            var reloaded = await _repo.GetJobByIdAsync(tenantId, id, asNoTracking: true, ct) ?? entity;
            var customerNames = await _repo.GetCustomerNamesAsync(tenantId, [reloaded.CustomerId], ct);
            return ServiceResult<JobDto>.Ok(
                MapJob(reloaded, customerNames.GetValueOrDefault(reloaded.CustomerId)),
                "Job updated successfully.");
        }, $"updating job {id}", ct);

    public Task<ServiceResult<bool>> DeleteAsync(long tenantId, long id, CancellationToken ct = default) =>
        ExecuteAsync(async () =>
        {
            var entity = await _repo.GetJobByIdAsync(tenantId, id, asNoTracking: false, ct);
            if (entity == null)
                return ServiceResult<bool>.NotFound($"Job {id} not found.");

            entity.IsDelete = true;
            await _repo.UpdateJobAsync(entity, ct);
            return ServiceResult<bool>.Ok(true, "Job deleted successfully.");
        }, $"deleting job {id}", ct);

    private async Task<(ServiceResult<JobDto>? Error, long? RateCardId, UnitsType? UnitType)> ValidateAndResolveJobInputAsync(
        long tenantId,
        long vehicleId,
        long? implementAssetId,
        long? rateCardId,
        UnitsType? unitType,
        long driverId,
        long customerId,
        decimal from,
        decimal? to,
        long? existingVehicleId,
        long? existingImplementId,
        long? existingDriverId,
        CancellationToken ct)
    {
        if (to.HasValue && to.Value < from)
            return (ServiceResult<JobDto>.BadRequest("Ending reading (To) cannot be less than starting reading (From)."), null, null);

        var vehicle = await _repo.GetVehicleByIdAsync(tenantId, vehicleId, ct);
        if (vehicle == null)
            return (ServiceResult<JobDto>.NotFound($"Vehicle {vehicleId} not found."), null, null);

        if (vehicleId != existingVehicleId &&
            (vehicle.VehicleStatus == Status.Inactive || vehicle.VehicleStatus == Status.Maintenance))
        {
            return (ServiceResult<JobDto>.BadRequest($"Vehicle {vehicle.VehicleNumber} is currently {vehicle.VehicleStatus}."), null, null);
        }

        if (!vehicle.IsImplement && implementAssetId.HasValue)
            return (ServiceResult<JobDto>.BadRequest("Selected vehicle does not use implements. Remove ImplementAssetId."), null, null);

        if (vehicle.IsImplement && !implementAssetId.HasValue)
            return (ServiceResult<JobDto>.BadRequest("Selected vehicle uses implements. Please select an Implement."), null, null);

        if (vehicle.IsImplement && implementAssetId.HasValue)
        {
            var asset = await _repo.GetImplementAssetByIdAsync(tenantId, implementAssetId.Value, ct);
            if (asset == null)
                return (ServiceResult<JobDto>.NotFound($"Implement asset {implementAssetId.Value} not found."), null, null);

            if (implementAssetId.Value != existingImplementId &&
                (asset.Status == Status.Inactive || asset.Status == Status.Maintenance))
            {
                return (ServiceResult<JobDto>.BadRequest($"Implement asset {asset.ImplementCode} is currently {asset.Status}."), null, null);
            }

            if (!await _repo.IsImplementCompatibleWithVehicleAsync(tenantId, implementAssetId.Value, vehicle.VehicleTypeId, ct))
                return (ServiceResult<JobDto>.BadRequest("Selected implement is not compatible with the chosen vehicle type."), null, null);
        }

        if (driverId != existingDriverId)
        {
            if (!await _repo.DriverUserExistsAsync(tenantId, driverId, ct))
                return (ServiceResult<JobDto>.NotFound($"Driver user {driverId} not found or does not have an active Driver role/profile."), null, null);
        }
        else if (!await _repo.UserExistsAsync(tenantId, driverId, ct))
        {
            return (ServiceResult<JobDto>.NotFound($"Driver user {driverId} not found."), null, null);
        }

        if (!await _repo.CustomerExistsAsync(tenantId, customerId, ct))
            return (ServiceResult<JobDto>.NotFound($"Customer user {customerId} not found or does not have an active Customer/Client role."), null, null);

        // Rate cards belong strictly either to Vehicle (when no implement) or to Implement (never both).
        var targetVehicleId = vehicle.IsImplement ? (long?)null : vehicleId;
        var targetImplementId = vehicle.IsImplement ? implementAssetId : null;

        long? resolvedRateCardId = rateCardId;
        var resolvedUnitType = unitType;

        if (rateCardId.HasValue)
        {
            var rateCard = await _repo.GetRateCardByIdAsync(tenantId, rateCardId.Value, asNoTracking: true, ct);
            if (rateCard == null)
                return (ServiceResult<JobDto>.NotFound($"Rate card {rateCardId.Value} not found."), null, null);

            if (rateCard.VehicleId != targetVehicleId || rateCard.ImplementAssetId != targetImplementId)
            {
                var scopeLabel = vehicle.IsImplement ? "selected implement" : "selected vehicle";
                return (ServiceResult<JobDto>.BadRequest($"Selected rate card does not belong to the {scopeLabel}."), null, null);
            }

            if (resolvedUnitType.HasValue)
            {
                if (!RateCardSupportsUnit(rateCard, resolvedUnitType.Value))
                    return (ServiceResult<JobDto>.BadRequest($"Unit type '{resolvedUnitType.Value}' does not match the selected rate card."), null, null);
            }
            else
            {
                resolvedUnitType = rateCard.CalculationType_1;
            }
        }
        else
        {
            var targetCards = await _repo.GetRateCardsForTargetAsync(tenantId, targetVehicleId, targetImplementId, ct);
            if (targetCards.Count > 0)
            {
                if (resolvedUnitType.HasValue)
                {
                    var matchingCards = targetCards.Where(c => RateCardSupportsUnit(c, resolvedUnitType.Value)).ToList();
                    if (matchingCards.Count == 0)
                        return (ServiceResult<JobDto>.BadRequest($"Unit type '{resolvedUnitType.Value}' does not match any rate card configured for this selection."), null, null);

                    if (matchingCards.Count > 1)
                        return (ServiceResult<JobDto>.BadRequest($"Multiple rate cards match unit type '{resolvedUnitType.Value}' for this selection. Please specify RateCardId."), null, null);

                    resolvedRateCardId = matchingCards[0].RateCardId;
                }
                else if (targetCards.Count == 1)
                {
                    resolvedRateCardId = targetCards[0].RateCardId;
                    resolvedUnitType = targetCards[0].CalculationType_1;
                }
                else
                {
                    return (ServiceResult<JobDto>.BadRequest("Multiple rate cards exist for this selection. Please specify RateCardId or UnitType."), null, null);
                }
            }
        }

        return (null, resolvedRateCardId, resolvedUnitType);
    }

    private static bool RateCardSupportsUnit(RateCard card, UnitsType unitType) =>
        card.CalculationType_1 == unitType ||
        (card.CalculationType_2.HasValue && card.CalculationType_2.Value == unitType);

    private static JobDto MapJob(Job j, string? customerName = null) => new()
    {
        JobId = j.JobId,
        TenantId = j.TenantId,
        VehicleId = j.VehicleId,
        VehicleNumber = j.Vehicle?.VehicleNumber,
        ImplementAssetId = j.ImplementAssetId,
        ImplementCode = j.ImplementAsset?.ImplementCode,
        ImplementName = j.ImplementAsset?.Name,
        RateCardId = j.RateCardId,
        RateCardAmount = j.RateCard?.Amount,
        UnitType = j.UnitType,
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

            if (await _repo.GetJobByIdAsync(tenantId, request.JobId, asNoTracking: true, ct) == null)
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
