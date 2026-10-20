using CarLedger.WebServices.Application.Reminders.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;

public sealed class ListVehicleRemindersUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<Reminder> reminderReadRepository,
    IValidator<ListVehicleRemindersInput> validator) : IListVehicleRemindersUseCase
{
    public async Task<Result<ListVehicleRemindersOutput>> ExecuteAsync(
        ListVehicleRemindersInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleRemindersOutput>.Failure(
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
            return Result<ListVehicleRemindersOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var reminders = await reminderReadRepository.ListAsync(
            reminder => reminder.VehicleId == input.VehicleId,
            cancellationToken);

        var today = ColombiaCalendar.Today();
        var currentOdometer = vehicle.CurrentOdometer;

        var mapped = reminders
            .OrderBy(reminder => StatusRank(reminder.Status))
            .ThenBy(reminder => ProximityDateKey(reminder, today))
            .ThenBy(reminder => ProximityOdometerKey(reminder, currentOdometer))
            .Select(ReminderMapper.ToItem)
            .ToArray();

        return Result<ListVehicleRemindersOutput>.Success(
            new ListVehicleRemindersOutput { Items = mapped });
    }

    private static int StatusRank(string status) =>
        status == ReminderStatuses.Pending ? 0 : 1;

    private static int ProximityDateKey(Reminder reminder, DateOnly today)
    {
        if (reminder.DueDate is null)
        {
            return int.MaxValue;
        }

        return reminder.DueDate.Value.DayNumber - today.DayNumber;
    }

    private static int ProximityOdometerKey(Reminder reminder, int currentOdometer)
    {
        if (reminder.DueOdometer is null)
        {
            return int.MaxValue;
        }

        return reminder.DueOdometer.Value - currentOdometer;
    }

    private static Result<ListVehicleRemindersOutput> NotFound() =>
        Result<ListVehicleRemindersOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
