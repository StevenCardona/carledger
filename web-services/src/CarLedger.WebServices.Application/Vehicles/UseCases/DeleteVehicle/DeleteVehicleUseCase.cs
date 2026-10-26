using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public sealed class DeleteVehicleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<VehicleOwnership> ownershipRepository,
    IUnitOfWork unitOfWork,
    IValidator<DeleteVehicleInput> validator) : IDeleteVehicleUseCase
{
    public async Task<Result<DeleteVehicleOutput>> ExecuteAsync(
        DeleteVehicleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteVehicleOutput>.Failure(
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
            return Result<DeleteVehicleOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return Result<DeleteVehicleOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var vehicle = await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<DeleteVehicleOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        // ListAsync uses AsNoTracking; reload for update.
        var trackedOwnership = await ownershipRepository.GetByIdAsync(ownership.Id, cancellationToken);
        if (trackedOwnership is not null && trackedOwnership.EndedOn is null)
        {
            trackedOwnership.EndedOn = ColombiaCalendar.Today();
            ownershipRepository.Update(trackedOwnership);
        }

        vehicle.Status = VehicleStatuses.Inactive;
        vehicle.RemovalReason = VehicleRemovalReasons.Normalize(input.Reason!);
        vehicleRepository.Remove(vehicle);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteVehicleOutput>.Success(new DeleteVehicleOutput());
    }
}
