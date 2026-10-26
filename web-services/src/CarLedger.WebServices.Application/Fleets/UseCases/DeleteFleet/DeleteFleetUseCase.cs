using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Fleets;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.DeleteFleet;

public sealed class DeleteFleetUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Fleet> fleetRepository,
    IRepository<FleetVehicle> fleetVehicleRepository,
    IUnitOfWork unitOfWork,
    IValidator<DeleteFleetInput> validator) : IDeleteFleetUseCase
{
    public async Task<Result<DeleteFleetOutput>> ExecuteAsync(
        DeleteFleetInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteFleetOutput>.Failure(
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
            return Result<DeleteFleetOutput>.Failure(profile.Status, profile.Messages);
        }

        var fleet = await fleetRepository.GetByIdAsync(input.FleetId, cancellationToken);
        if (fleet is null || fleet.OwnerUserId != profile.Data!.Id)
        {
            return Result<DeleteFleetOutput>.Failure(
                ResultStatus.NotFound,
                new Message("FLEET_NOT_FOUND", "Fleet was not found."));
        }

        var links = await fleetVehicleRepository.ListAsync(
            link => link.FleetId == fleet.Id,
            cancellationToken);
        foreach (var link in links)
        {
            fleetVehicleRepository.Remove(link);
        }

        fleetRepository.Remove(fleet);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeleteFleetOutput>.Success(new DeleteFleetOutput { FleetId = fleet.Id });
    }
}
