using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;

public sealed class ListVehicleActivitiesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IValidator<ListVehicleActivitiesInput> validator) : IListVehicleActivitiesUseCase
{
    public async Task<Result<ListVehicleActivitiesOutput>> ExecuteAsync(
        ListVehicleActivitiesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleActivitiesOutput>.Failure(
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
            return Result<ListVehicleActivitiesOutput>.Failure(profile.Status, profile.Messages);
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

        var activities = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == vehicle.Id,
            cancellationToken);

        var items = activities
            .OrderByDescending(activity => activity.StartedOn)
            .ThenByDescending(activity => activity.Id)
            .Select(VehicleMapper.ToActivityItem)
            .ToArray();

        return Result<ListVehicleActivitiesOutput>.Success(
            new ListVehicleActivitiesOutput { Items = items });
    }

    private static Result<ListVehicleActivitiesOutput> NotFound() =>
        Result<ListVehicleActivitiesOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
}
