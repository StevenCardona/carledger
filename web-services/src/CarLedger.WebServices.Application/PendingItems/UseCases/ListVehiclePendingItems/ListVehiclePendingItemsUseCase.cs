using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;

public sealed class ListVehiclePendingItemsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<PendingItem> pendingItemReadRepository,
    IValidator<ListVehiclePendingItemsInput> validator) : IListVehiclePendingItemsUseCase
{
    public async Task<Result<ListVehiclePendingItemsOutput>> ExecuteAsync(
        ListVehiclePendingItemsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehiclePendingItemsOutput>.Failure(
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
            return Result<ListVehiclePendingItemsOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        var vehicle = ownership is null
            ? null
            : await vehicleReadRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<ListVehiclePendingItemsOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var status = string.IsNullOrWhiteSpace(input.Status)
            ? PendingItemStatuses.Pending
            : input.Status.Trim().ToLowerInvariant();
        var items = await pendingItemReadRepository.ListAsync(
            item => item.VehicleId == input.VehicleId
                && (status == "all" || item.Status == status),
            cancellationToken);

        var projected = await PendingItemMapper.ProjectAsync(
            items,
            [vehicle],
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            cancellationToken);

        return Result<ListVehiclePendingItemsOutput>.Success(
            new ListVehiclePendingItemsOutput { Items = projected });
    }
}
