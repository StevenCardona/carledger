using CarLedger.WebServices.Application.PendingItems;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;

public sealed class ListVehiclesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IReadOnlyRepository<PendingItem> pendingItemReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IValidator<ListVehiclesInput> validator) : IListVehiclesUseCase
{
    public async Task<Result<ListVehiclesOutput>> ExecuteAsync(
        ListVehiclesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehiclesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListVehiclesOutput>.Failure(profile.Status, profile.Messages);
        }

        var accessList = await vehicleAccessService.ListAccessibleAsync(
            profile.Data!.Id,
            cancellationToken);

        if (accessList.Count == 0)
        {
            return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = [] });
        }

        var roleByVehicleId = accessList.ToDictionary(access => access.VehicleId, access => access.Role);
        var vehicleIds = roleByVehicleId.Keys.ToHashSet();
        var vehicles = await vehicleReadRepository.ListAsync(
            vehicle => vehicleIds.Contains(vehicle.Id) && vehicle.Status == VehicleStatuses.Active,
            cancellationToken);

        var classIds = vehicles.Select(vehicle => vehicle.VehicleClassId).ToHashSet();
        var classes = await classReadRepository.ListAsync(
            item => classIds.Contains(item.Id),
            cancellationToken);
        var classesById = classes.ToDictionary(item => item.Id);

        var activities = vehicles.Count == 0
            ? Array.Empty<VehicleActivity>()
            : await activityReadRepository.ListAsync(
                activity => vehicleIds.Contains(activity.VehicleId) && activity.EndedOn == null,
                cancellationToken);
        var activityByVehicleId = activities
            .GroupBy(activity => activity.VehicleId)
            .ToDictionary(group => group.Key, group => group.First());

        var pendingItems = vehicles.Count == 0
            ? Array.Empty<PendingItem>()
            : await pendingItemReadRepository.ListAsync(
                item =>
                    vehicleIds.Contains(item.VehicleId)
                    && item.Status == PendingItemStatuses.Pending,
                cancellationToken);

        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var orderedVehicles = vehicles
            .OrderBy(v => v.Plate, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var namesByVehicleId = await VehicleNaming.ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            orderedVehicles,
            cancellationToken);
        var summariesByVehicleId = await summaryCalculator.CalculateManyAsync(
            orderedVehicles.Select(vehicle => vehicle.Id).ToArray(),
            from,
            to,
            cancellationToken);
        var pendingProjected = await PendingItemMapper.ProjectAsync(
            pendingItems,
            orderedVehicles,
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);
        var pendingByVehicleId = pendingProjected
            .GroupBy(item => item.VehicleId)
            .ToDictionary(group => group.Key, group => group.ToArray());
        var photoUrls = await VehiclePhotoResolver.ResolveUrlsAsync(
            attachmentReadRepository,
            objectStorage,
            orderedVehicles.Select(vehicle => vehicle.Id).ToArray(),
            cancellationToken);
        var items = new List<VehicleListItem>(orderedVehicles.Length);

        foreach (var vehicle in orderedVehicles)
        {
            namesByVehicleId.TryGetValue(vehicle.Id, out var names);
            classesById.TryGetValue(vehicle.VehicleClassId, out var vehicleClass);
            activityByVehicleId.TryGetValue(vehicle.Id, out var currentActivity);
            pendingByVehicleId.TryGetValue(vehicle.Id, out var vehiclePending);
            vehiclePending ??= [];
            photoUrls.TryGetValue(vehicle.Id, out var photoUrl);
            summariesByVehicleId.TryGetValue(vehicle.Id, out var periodSummary);
            periodSummary ??= new VehiclePeriodSummary
            {
                From = from,
                To = to,
                TotalExpenses = 0,
                TotalIncomes = 0,
                Profit = 0,
                Currency = "COP",
                KmDriven = 0,
                CostPerKm = null,
                FuelConsumptionKmPerGallon = null
            };

            var upcomingCount = vehiclePending.Count(item => item.Urgency != PendingUrgencies.Ok);

            roleByVehicleId.TryGetValue(vehicle.Id, out var myRole);
            items.Add(VehicleMapper.ToListItem(
                vehicle,
                names,
                vehicleClass?.Name ?? "Vehículo",
                vehicleClass?.Group ?? "light",
                MonthSummaryItem.FromPeriodSummary(periodSummary),
                currentActivity,
                upcomingCount,
                photoUrl,
                vehiclePending.FirstOrDefault(),
                myRole ?? VehicleMemberRoles.Owner));
        }

        return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = items });
    }
}
