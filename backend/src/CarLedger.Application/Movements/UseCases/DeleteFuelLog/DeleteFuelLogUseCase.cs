using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.UseCases.DeleteFuelLog;

/// <summary>
/// Deletes a fuel log (soft delete). The odometer reading it created stays: it is what the dashboard showed.
/// </summary>
public class DeleteFuelLogUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FuelLog> fuelLogs,
    IUnitOfWork unitOfWork)
{
    public async Task<Result> ExecuteAsync(Guid actorId, Guid vehicleId, Guid fuelLogId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result.Failure(VehicleErrors.NotFound());
        }

        FuelLog? fuelLog = await fuelLogs.GetByIdAsync(fuelLogId, cancellationToken);
        if (fuelLog is null || fuelLog.VehicleId != vehicleId)
        {
            return Result.Failure(MovementErrors.FuelLogNotFound());
        }

        fuelLogs.Remove(fuelLog);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
