using CarLedger.WebServices.Application.Reminders.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;

public sealed class CreateReminderUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IRepository<Reminder> reminderRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateReminderInput> validator) : ICreateReminderUseCase
{
    public async Task<Result<CreateReminderOutput>> ExecuteAsync(
        CreateReminderInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateReminderOutput>.Failure(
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
            return Result<CreateReminderOutput>.Failure(profile.Status, profile.Messages);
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

        if (input.DueOdometer is not null && input.DueOdometer.Value < vehicle.CurrentOdometer)
        {
            return Result<CreateReminderOutput>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ODOMETER_REGRESSION",
                    "Due odometer cannot be less than the vehicle current odometer."));
        }

        var reminder = new Reminder
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            ReminderType = ReminderTypes.Normalize(input.Type),
            DueDate = input.DueDate,
            DueOdometer = input.DueOdometer,
            Status = ReminderStatuses.Pending,
            Channel = "in_app",
            Notes = NormalizeOptional(input.Notes)
        };

        reminderRepository.Add(reminder);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateReminderOutput>.Success(new CreateReminderOutput
        {
            Reminder = ReminderMapper.ToItem(reminder)
        });
    }

    private static Result<CreateReminderOutput> NotFound() =>
        Result<CreateReminderOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
