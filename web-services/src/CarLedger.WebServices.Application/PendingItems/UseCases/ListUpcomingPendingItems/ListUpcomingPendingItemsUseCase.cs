using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;

/// <summary>Pending items across the user's vehicles, most urgent first ("Lo que viene" on the dashboard).</summary>
public sealed class ListUpcomingPendingItemsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<PendingItem> pendingItemReadRepository,
    IValidator<ListUpcomingPendingItemsInput> validator) : IListUpcomingPendingItemsUseCase
{
    public async Task<Result<ListUpcomingPendingItemsOutput>> ExecuteAsync(
        ListUpcomingPendingItemsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListUpcomingPendingItemsOutput>.Failure(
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
            return Result<ListUpcomingPendingItemsOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            profile.Data!.Id,
            cancellationToken);
        var vehicleIds = ownerships.Select(ownership => ownership.VehicleId).ToHashSet();

        if (input.VehicleId is { } scopedVehicleId)
        {
            if (!vehicleIds.Contains(scopedVehicleId))
            {
                return Result<ListUpcomingPendingItemsOutput>.Failure(
                    ResultStatus.NotFound,
                    new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
            }

            vehicleIds = [scopedVehicleId];
        }

        if (vehicleIds.Count == 0)
        {
            return Result<ListUpcomingPendingItemsOutput>.Success(
                new ListUpcomingPendingItemsOutput { Items = [] });
        }

        var vehicles = await vehicleReadRepository.ListAsync(
            vehicle => vehicleIds.Contains(vehicle.Id) && vehicle.Status == VehicleStatuses.Active,
            cancellationToken);
        var activeVehicleIds = vehicles.Select(vehicle => vehicle.Id).ToHashSet();
        var items = await pendingItemReadRepository.ListAsync(
            item => activeVehicleIds.Contains(item.VehicleId) && item.Status == PendingItemStatuses.Pending,
            cancellationToken);

        var projected = await PendingItemMapper.ProjectAsync(
            items,
            vehicles,
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        var limit = input.Limit ?? ListUpcomingPendingItemsInput.DefaultLimit;
        return Result<ListUpcomingPendingItemsOutput>.Success(
            new ListUpcomingPendingItemsOutput { Items = projected.Take(limit).ToArray() });
    }
}
