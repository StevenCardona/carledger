using CarLedger.WebServices.Application.Fleets.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Fleets;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;

public sealed class CreateFleetUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Fleet> fleetRepository,
    IRepository<FleetVehicle> fleetVehicleRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<CreateFleetInput> validator) : ICreateFleetUseCase
{
    public async Task<Result<CreateFleetOutput>> ExecuteAsync(
        CreateFleetInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateFleetOutput>.Failure(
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
            return Result<CreateFleetOutput>.Failure(profile.Status, profile.Messages);
        }

        var name = input.Name.Trim();
        var duplicates = await fleetRepository.ListAsync(
            fleet => fleet.OwnerUserId == profile.Data!.Id && fleet.Name == name,
            cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<CreateFleetOutput>.Failure(
                ResultStatus.Conflict,
                new Message("FLEET_NAME_EXISTS", "Ya tienes una flota con ese nombre."));
        }

        var vehicleIds = (input.VehicleIds ?? [])
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        foreach (var vehicleId in vehicleIds)
        {
            var canEdit = await vehicleAccessService.CanAsync(
                vehicleId,
                profile.Data!.Id,
                VehicleAccessActions.EditVehicle,
                cancellationToken);
            if (!canEdit)
            {
                return Result<CreateFleetOutput>.Failure(
                    ResultStatus.Forbidden,
                    new Message("VEHICLE_FORBIDDEN", "No puedes agrupar uno de los vehículos."));
            }
        }

        var fleetId = Guid.NewGuid();
        fleetRepository.Add(new Fleet
        {
            Id = fleetId,
            OwnerUserId = profile.Data!.Id,
            Name = name
        });

        foreach (var vehicleId in vehicleIds)
        {
            fleetVehicleRepository.Add(new FleetVehicle
            {
                Id = Guid.NewGuid(),
                FleetId = fleetId,
                VehicleId = vehicleId
            });
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateFleetOutput>.Success(new CreateFleetOutput
        {
            Fleet = new FleetItem
            {
                Id = fleetId,
                Name = name,
                VehicleIds = vehicleIds
            }
        });
    }
}
