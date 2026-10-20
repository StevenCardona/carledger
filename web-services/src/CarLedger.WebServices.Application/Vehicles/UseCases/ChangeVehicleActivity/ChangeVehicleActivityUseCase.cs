using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public sealed class ChangeVehicleActivityUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IRepository<VehicleActivity> activityRepository,
    IUnitOfWork unitOfWork,
    IValidator<ChangeVehicleActivityInput> validator) : IChangeVehicleActivityUseCase
{
    public async Task<Result<ChangeVehicleActivityOutput>> ExecuteAsync(
        ChangeVehicleActivityInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ChangeVehicleActivityOutput>.Failure(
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
            return Result<ChangeVehicleActivityOutput>.Failure(profile.Status, profile.Messages);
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

        var currentActivities = await activityRepository.ListAsync(
            activity => activity.VehicleId == vehicle.Id && activity.EndedOn == null,
            cancellationToken);

        var today = ColombiaCalendar.Today();
        foreach (var current in currentActivities)
        {
            // ListAsync uses AsNoTracking; reload for update.
            var tracked = await activityRepository.GetByIdAsync(current.Id, cancellationToken);
            if (tracked is null || tracked.EndedOn is not null)
            {
                continue;
            }

            tracked.EndedOn = today;
            activityRepository.Update(tracked);
        }

        var created = new VehicleActivity
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicle.Id,
            ActivityType = VehicleActivityTypes.Normalize(input.ActivityType),
            PlatformOrClient = string.IsNullOrWhiteSpace(input.PlatformOrClient)
                ? null
                : input.PlatformOrClient.Trim(),
            StartedOn = input.StartedOn,
            EndedOn = null
        };

        activityRepository.Add(created);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ChangeVehicleActivityOutput>.Success(new ChangeVehicleActivityOutput
        {
            Activity = VehicleMapper.ToActivityItem(created)
        });
    }

    private static Result<ChangeVehicleActivityOutput> NotFound() =>
        Result<ChangeVehicleActivityOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
