using CarLedger.WebServices.Application.Fleets.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Fleets;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;

public sealed class SetFleetVehiclesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Fleet> fleetRepository,
    IRepository<FleetVehicle> fleetVehicleRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<SetFleetVehiclesInput> validator) : ISetFleetVehiclesUseCase
{
    public async Task<Result<SetFleetVehiclesOutput>> ExecuteAsync(
        SetFleetVehiclesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<SetFleetVehiclesOutput>.Failure(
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
            return Result<SetFleetVehiclesOutput>.Failure(profile.Status, profile.Messages);
        }

        var fleet = await fleetRepository.GetByIdAsync(input.FleetId, cancellationToken);
        if (fleet is null || fleet.OwnerUserId != profile.Data!.Id)
        {
            return Result<SetFleetVehiclesOutput>.Failure(
                ResultStatus.NotFound,
                new Message("FLEET_NOT_FOUND", "Fleet was not found."));
        }

        var desired = input.VehicleIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        foreach (var vehicleId in desired)
        {
            var canEdit = await vehicleAccessService.CanAsync(
                vehicleId,
                profile.Data.Id,
                VehicleAccessActions.EditVehicle,
                cancellationToken);
            if (!canEdit)
            {
                return Result<SetFleetVehiclesOutput>.Failure(
                    ResultStatus.Forbidden,
                    new Message("VEHICLE_FORBIDDEN", "No puedes agrupar uno de los vehículos."));
            }
        }

        var existing = await fleetVehicleRepository.ListAsync(
            link => link.FleetId == fleet.Id,
            cancellationToken);
        var existingIds = existing.Select(link => link.VehicleId).ToHashSet();

        foreach (var link in existing.Where(link => !desired.Contains(link.VehicleId)))
        {
            fleetVehicleRepository.Remove(link);
        }

        foreach (var vehicleId in desired.Where(id => !existingIds.Contains(id)))
        {
            fleetVehicleRepository.Add(new FleetVehicle
            {
                Id = Guid.NewGuid(),
                FleetId = fleet.Id,
                VehicleId = vehicleId
            });
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<SetFleetVehiclesOutput>.Success(new SetFleetVehiclesOutput
        {
            Fleet = new FleetItem
            {
                Id = fleet.Id,
                Name = fleet.Name,
                VehicleIds = desired
            }
        });
    }
}
