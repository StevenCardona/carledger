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
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IReadOnlyRepository<Reminder> reminderReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IValidator<ListVehiclesInput> validator) : IListVehiclesUseCase
{
    private const int UpcomingDateWindowDays = 60;
    private const int UpcomingOdometerWindowKm = 2000;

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

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            profile.Data!.Id,
            cancellationToken);

        if (ownerships.Count == 0)
        {
            return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = [] });
        }

        var vehicleIds = ownerships.Select(ownership => ownership.VehicleId).ToHashSet();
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

        var reminders = vehicles.Count == 0
            ? Array.Empty<Reminder>()
            : await reminderReadRepository.ListAsync(
                reminder =>
                    vehicleIds.Contains(reminder.VehicleId)
                    && reminder.Status == ReminderStatuses.Pending,
                cancellationToken);
        var remindersByVehicleId = reminders
            .GroupBy(reminder => reminder.VehicleId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<Reminder>)group.ToArray());

        var upcomingCutoff = ColombiaCalendar.Today().AddDays(UpcomingDateWindowDays);
        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var photoUrls = await VehiclePhotoResolver.ResolveUrlsAsync(
            attachmentReadRepository,
            objectStorage,
            vehicles.Select(vehicle => vehicle.Id).ToArray(),
            cancellationToken);
        var items = new List<VehicleListItem>(vehicles.Count);

        foreach (var vehicle in vehicles.OrderBy(v => v.Plate, StringComparer.OrdinalIgnoreCase))
        {
            var names = await VehicleNaming.ResolveAsync(
                trimReadRepository,
                modelReadRepository,
                makeReadRepository,
                vehicle.TrimId,
                vehicle.MakeId,
                vehicle.ModelId,
                cancellationToken);
            classesById.TryGetValue(vehicle.VehicleClassId, out var vehicleClass);
            activityByVehicleId.TryGetValue(vehicle.Id, out var currentActivity);
            remindersByVehicleId.TryGetValue(vehicle.Id, out var vehicleReminders);
            vehicleReminders ??= Array.Empty<Reminder>();
            photoUrls.TryGetValue(vehicle.Id, out var photoUrl);

            var upcomingCount = vehicleReminders.Count(reminder =>
                IsUpcoming(reminder, vehicle.CurrentOdometer, upcomingCutoff));

            var periodSummary = await summaryCalculator.CalculateAsync(
                vehicle.Id,
                from,
                to,
                cancellationToken);
            items.Add(VehicleMapper.ToListItem(
                vehicle,
                names,
                vehicleClass?.Name ?? "Vehículo",
                vehicleClass?.Group ?? "light",
                MonthSummaryItem.FromPeriodSummary(periodSummary),
                currentActivity,
                upcomingCount,
                photoUrl));
        }

        return Result<ListVehiclesOutput>.Success(new ListVehiclesOutput { Items = items });
    }

    private static bool IsUpcoming(
        Reminder reminder,
        int currentOdometer,
        DateOnly upcomingCutoff)
    {
        if (reminder.DueDate is { } dueDate)
        {
            return dueDate <= upcomingCutoff;
        }

        if (reminder.DueOdometer is { } dueOdometer)
        {
            return dueOdometer - currentOdometer <= UpcomingOdometerWindowKm;
        }

        // Pending with no trigger still counts as something to review.
        return true;
    }
}
