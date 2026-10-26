using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.DeleteVehicleEvent;

public sealed class DeleteVehicleEventUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleEvent> eventRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<DeleteVehicleEventInput> validator) : IDeleteVehicleEventUseCase
{
    public async Task<Result<DeleteVehicleEventOutput>> ExecuteAsync(
        DeleteVehicleEventInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteVehicleEventOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<DeleteVehicleEventOutput>.Failure(profile.Status, profile.Messages);
        }

        var vehicleEvent = await eventRepository.GetByIdAsync(input.EventId, cancellationToken);
        if (vehicleEvent is null)
        {
            return NotFound();
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            vehicleEvent.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return denial.Status == ResultStatus.NotFound
                ? NotFound()
                : Result<DeleteVehicleEventOutput>.Failure(denial.Status, denial.Message);
        }

        eventRepository.Remove(vehicleEvent);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteVehicleEventOutput>.Success(
            new DeleteVehicleEventOutput { EventId = vehicleEvent.Id });
    }

    private static Result<DeleteVehicleEventOutput> NotFound() =>
        Result<DeleteVehicleEventOutput>.Failure(
            ResultStatus.NotFound,
            new Message("EVENT_NOT_FOUND", "Event was not found."));
}