using CarLedger.WebServices.Application.Reminders.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public sealed class UpdateReminderUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IRepository<Reminder> reminderRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdateReminderInput> validator) : IUpdateReminderUseCase
{
    public async Task<Result<UpdateReminderOutput>> ExecuteAsync(
        UpdateReminderInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateReminderOutput>.Failure(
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
            return Result<UpdateReminderOutput>.Failure(profile.Status, profile.Messages);
        }

        var reminder = await reminderRepository.GetByIdAsync(input.ReminderId, cancellationToken);
        if (reminder is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            reminder.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleReadRepository.GetByIdAsync(reminder.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var dueOdometerChanged = input.DueOdometer != reminder.DueOdometer;
        if (dueOdometerChanged
            && input.DueOdometer is not null
            && input.DueOdometer.Value < vehicle.CurrentOdometer)
        {
            return Result<UpdateReminderOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ODOMETER_REGRESSION",
                    "Due odometer cannot be less than the vehicle current odometer."));
        }

        reminder.ReminderType = ReminderTypes.Normalize(input.Type);
        reminder.DueDate = input.DueDate;
        reminder.DueOdometer = input.DueOdometer;
        reminder.Status = ReminderStatuses.Normalize(input.Status);
        reminder.Notes = NormalizeOptional(input.Notes);

        reminderRepository.Update(reminder);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UpdateReminderOutput>.Success(new UpdateReminderOutput
        {
            Reminder = ReminderMapper.ToItem(reminder)
        });
    }

    private static Result<UpdateReminderOutput> NotFound() =>
        Result<UpdateReminderOutput>.Failure(
            ResultStatus.NotFound,
            new Message("REMINDER_NOT_FOUND", "Reminder was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
