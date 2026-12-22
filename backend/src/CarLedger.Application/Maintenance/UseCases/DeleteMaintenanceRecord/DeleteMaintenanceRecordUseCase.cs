using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Maintenance.UseCases.DeleteMaintenanceRecord;

/// <summary>
/// Hides a maintenance record (soft delete). Its odometer reading stays.
/// </summary>
public class DeleteMaintenanceRecordUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<MaintenanceRecord> records,
    IUnitOfWork unitOfWork)
{
    public async Task<Result> ExecuteAsync(Guid actorId, Guid vehicleId, Guid recordId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result.Failure(VehicleErrors.NotFound());
        }

        MaintenanceRecord? record = await records.GetByIdAsync(recordId, cancellationToken);
        if (record is null || record.VehicleId != vehicleId)
        {
            return Result.Failure(MaintenanceErrors.NotFound());
        }

        records.Remove(record);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
