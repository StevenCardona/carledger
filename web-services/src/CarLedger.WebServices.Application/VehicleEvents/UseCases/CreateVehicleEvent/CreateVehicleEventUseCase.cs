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

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;

public sealed class CreateVehicleEventUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleEvent> eventRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<CreateVehicleEventInput> validator) : ICreateVehicleEventUseCase
{
    public async Task<Result<CreateVehicleEventOutput>> ExecuteAsync(
        CreateVehicleEventInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateVehicleEventOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreateVehicleEventOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.RecordMovement,
            cancellationToken);
        if (denial is not null)
        {
            return Result<CreateVehicleEventOutput>.Failure(denial.Status, denial.Message);
        }

        var vehicleEvent = new VehicleEvent
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            CreatedByUserId = profile.Data.Id
        };
        var rule = await VehicleEventWriter.ApplyAsync(
            vehicleEvent,
            input,
            expenseReadRepository,
            cancellationToken);
        if (rule is not null)
        {
            return Result<CreateVehicleEventOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        eventRepository.Add(vehicleEvent);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateVehicleEventOutput>.Success(new CreateVehicleEventOutput
        {
            Event = VehicleEventMapper.ToItem(vehicleEvent)
        });
    }
}