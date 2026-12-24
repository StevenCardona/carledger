using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements;

/// <summary>
/// Checks that the fuel log or expense a receipt belongs to is one of the user's vehicle.
/// </summary>
public class ReceiptOwner(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<Expense> expenses,
    IReadOnlyRepository<MaintenanceRecord> maintenanceRecords)
{
    public async Task<bool> ExistsAsync(
        Guid actorId,
        Guid vehicleId,
        AttachmentOwnerType ownerType,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return false;
        }

        bool exists = ownerType switch
        {
            AttachmentOwnerType.FuelLog => await fuelLogs.AnyAsync(
                fuelLog => fuelLog.Id == ownerId && fuelLog.VehicleId == vehicleId,
                cancellationToken),
            AttachmentOwnerType.Expense => await expenses.AnyAsync(
                expense => expense.Id == ownerId && expense.VehicleId == vehicleId,
                cancellationToken),
            AttachmentOwnerType.MaintenanceRecord => await maintenanceRecords.AnyAsync(
                record => record.Id == ownerId && record.VehicleId == vehicleId,
                cancellationToken),
            _ => false
        };

        return exists;
    }
}
