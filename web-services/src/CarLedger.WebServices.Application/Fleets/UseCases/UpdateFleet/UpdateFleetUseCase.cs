using CarLedger.WebServices.Application.Fleets.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Fleets;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;

public sealed class UpdateFleetUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Fleet> fleetRepository,
    IReadOnlyRepository<FleetVehicle> fleetVehicleReadRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdateFleetInput> validator) : IUpdateFleetUseCase
{
    public async Task<Result<UpdateFleetOutput>> ExecuteAsync(
        UpdateFleetInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateFleetOutput>.Failure(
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
            return Result<UpdateFleetOutput>.Failure(profile.Status, profile.Messages);
        }

        var fleet = await fleetRepository.GetByIdAsync(input.FleetId, cancellationToken);
        if (fleet is null || fleet.OwnerUserId != profile.Data!.Id)
        {
            return Result<UpdateFleetOutput>.Failure(
                ResultStatus.NotFound,
                new Message("FLEET_NOT_FOUND", "Fleet was not found."));
        }

        var name = input.Name.Trim();
        var duplicates = await fleetRepository.ListAsync(
            other =>
                other.OwnerUserId == profile.Data.Id
                && other.Name == name
                && other.Id != fleet.Id,
            cancellationToken);
        if (duplicates.Count > 0)
        {
            return Result<UpdateFleetOutput>.Failure(
                ResultStatus.Conflict,
                new Message("FLEET_NAME_EXISTS", "Ya tienes una flota con ese nombre."));
        }

        fleet.Name = name;
        fleetRepository.Update(fleet);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var links = await fleetVehicleReadRepository.ListAsync(
            link => link.FleetId == fleet.Id,
            cancellationToken);

        return Result<UpdateFleetOutput>.Success(new UpdateFleetOutput
        {
            Fleet = new FleetItem
            {
                Id = fleet.Id,
                Name = fleet.Name,
                VehicleIds = links.Select(link => link.VehicleId).ToArray()
            }
        });
    }
}
