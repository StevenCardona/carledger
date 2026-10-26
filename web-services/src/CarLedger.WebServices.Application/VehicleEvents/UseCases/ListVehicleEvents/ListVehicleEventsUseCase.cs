using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.VehicleEvents.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.ListVehicleEvents;

public sealed class ListVehicleEventsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleEvent> eventReadRepository,
    IVehicleAccessService vehicleAccessService,
    IValidator<ListVehicleEventsInput> validator) : IListVehicleEventsUseCase
{
    public async Task<Result<ListVehicleEventsOutput>> ExecuteAsync(
        ListVehicleEventsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleEventsOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListVehicleEventsOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (denial is not null)
        {
            return Result<ListVehicleEventsOutput>.Failure(denial.Status, denial.Message);
        }

        var events = await eventReadRepository.ListAsync(
            vehicleEvent => vehicleEvent.VehicleId == input.VehicleId,
            cancellationToken);

        var items = events
            .OrderByDescending(vehicleEvent => vehicleEvent.EventDate)
            .ThenByDescending(vehicleEvent => vehicleEvent.CreatedAt)
            .Select(VehicleEventMapper.ToItem)
            .ToArray();

        return Result<ListVehicleEventsOutput>.Success(new ListVehicleEventsOutput { Items = items });
    }
}