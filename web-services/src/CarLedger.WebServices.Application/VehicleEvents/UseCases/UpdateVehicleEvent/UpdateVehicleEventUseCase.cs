using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.VehicleEvents.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.UpdateVehicleEvent;

public sealed class UpdateVehicleEventUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleEvent> eventRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<UpdateVehicleEventInput> validator) : IUpdateVehicleEventUseCase
{
    public async Task<Result<UpdateVehicleEventOutput>> ExecuteAsync(
        UpdateVehicleEventInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateVehicleEventOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<UpdateVehicleEventOutput>.Failure(profile.Status, profile.Messages);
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
                : Result<UpdateVehicleEventOutput>.Failure(denial.Status, denial.Message);
        }

        var rule = await VehicleEventWriter.ApplyAsync(
            vehicleEvent,
            input,
            expenseReadRepository,
            cancellationToken);
        if (rule is not null)
        {
            return Result<UpdateVehicleEventOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        eventRepository.Update(vehicleEvent);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UpdateVehicleEventOutput>.Success(new UpdateVehicleEventOutput
        {
            Event = VehicleEventMapper.ToItem(vehicleEvent)
        });
    }

    private static Result<UpdateVehicleEventOutput> NotFound() =>
        Result<UpdateVehicleEventOutput>.Failure(
            ResultStatus.NotFound,
            new Message("EVENT_NOT_FOUND", "Event was not found."));
}