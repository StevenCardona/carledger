using CarLedger.WebServices.Application.Fleets.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Fleets;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.ListFleets;

public sealed class ListFleetsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<Fleet> fleetReadRepository,
    IReadOnlyRepository<FleetVehicle> fleetVehicleReadRepository,
    IValidator<ListFleetsInput> validator) : IListFleetsUseCase
{
    public async Task<Result<ListFleetsOutput>> ExecuteAsync(
        ListFleetsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListFleetsOutput>.Failure(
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
            return Result<ListFleetsOutput>.Failure(profile.Status, profile.Messages);
        }

        var fleets = await fleetReadRepository.ListAsync(
            fleet => fleet.OwnerUserId == profile.Data!.Id,
            cancellationToken);
        if (fleets.Count == 0)
        {
            return Result<ListFleetsOutput>.Success(new ListFleetsOutput { Items = [] });
        }

        var fleetIds = fleets.Select(fleet => fleet.Id).ToHashSet();
        var links = await fleetVehicleReadRepository.ListAsync(
            link => fleetIds.Contains(link.FleetId),
            cancellationToken);
        var vehicleIdsByFleet = links
            .GroupBy(link => link.FleetId)
            .ToDictionary(group => group.Key, group => group.Select(link => link.VehicleId).ToArray());

        var items = fleets
            .OrderBy(fleet => fleet.Name, StringComparer.OrdinalIgnoreCase)
            .Select(fleet => new FleetItem
            {
                Id = fleet.Id,
                Name = fleet.Name,
                VehicleIds = vehicleIdsByFleet.GetValueOrDefault(fleet.Id) ?? []
            })
            .ToArray();

        return Result<ListFleetsOutput>.Success(new ListFleetsOutput { Items = items });
    }
}
