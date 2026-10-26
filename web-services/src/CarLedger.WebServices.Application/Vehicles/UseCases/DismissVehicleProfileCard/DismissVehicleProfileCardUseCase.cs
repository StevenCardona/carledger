using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DismissVehicleProfileCard;

/// <summary>Sets <c>profile_card_dismissed_at</c> ("Ahora no" on Completa tu ficha — UX-08).</summary>
public sealed class DismissVehicleProfileCardUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IUnitOfWork unitOfWork) : IDismissVehicleProfileCardUseCase
{
    public async Task<Result<DismissVehicleProfileCardOutput>> ExecuteAsync(
        DismissVehicleProfileCardInput input,
        CancellationToken cancellationToken)
    {
        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<DismissVehicleProfileCardOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        var vehicle = ownership is null
            ? null
            : await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return Result<DismissVehicleProfileCardOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var dismissedAt = vehicle.ProfileCardDismissedAt ?? DateTimeOffset.UtcNow;
        if (vehicle.ProfileCardDismissedAt is null)
        {
            vehicle.ProfileCardDismissedAt = dismissedAt;
            vehicleRepository.Update(vehicle);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result<DismissVehicleProfileCardOutput>.Success(new DismissVehicleProfileCardOutput
        {
            VehicleId = vehicle.Id,
            ProfileCardDismissedAt = dismissedAt
        });
    }
}
