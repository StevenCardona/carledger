using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Legal.UseCases.GetDrivingRestriction;

/// <summary>
/// Whether the vehicle has pico y placa today. No rule is verified yet (normativa §7, BC-07 decisions), so the answer is
/// always "no rule"; the rule format arrives with the first official decree that is loaded.
/// </summary>
public class GetDrivingRestrictionUseCase(IReadOnlyRepository<Vehicle> vehicles)
{
    public async Task<Result<DrivingRestrictionOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId, cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<DrivingRestrictionOutput>.Failure(VehicleErrors.NotFound());
        }

        DrivingRestrictionOutput output = new(BogotaClock.Today(), false, false);

        return Result<DrivingRestrictionOutput>.Success(output);
    }
}
