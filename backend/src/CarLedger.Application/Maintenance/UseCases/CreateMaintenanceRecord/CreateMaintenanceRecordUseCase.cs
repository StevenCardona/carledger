using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Maintenance.UseCases.CreateMaintenanceRecord;

/// <summary>
/// Records a maintenance: what was done, the cost and the km. A typed km becomes an odometer reading (no
/// regression); without one the last known km is used. A typed workshop is found or added to the account's list.
/// </summary>
public class CreateMaintenanceRecordUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<MaintenanceRecord> records,
    IRepository<MaintenanceRecordItem> recordItems,
    IRepository<Workshop> workshops,
    IRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<MaintenanceType> maintenanceTypes,
    IUnitOfWork unitOfWork,
    MaintenanceRecordReader recordReader)
{
    public async Task<Result<MaintenanceRecordOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        CreateMaintenanceRecordInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        DateOnly date = input.Date ?? BogotaClock.Today();
        MaintenanceRecordFields fields = new(
            input.Items,
            input.TotalCost,
            date,
            input.PartsCost,
            input.LaborCost,
            input.DurationHours,
            input.IsCorrective ?? false,
            input.Note);
        Error? fieldsError = await fields.ValidateAsync(maintenanceTypes, BogotaClock.Today(), cancellationToken);
        if (fieldsError is not null)
        {
            return Fail(fieldsError);
        }

        Error? workshopError = WorkshopDirectory.Check(input.WorkshopName);
        if (workshopError is not null)
        {
            return Fail(workshopError);
        }

        int? km = input.Km;
        if (km is null)
        {
            km = await OdometerQueries.LastKmOnOrBeforeAsync(odometerReadings, vehicleId, date, cancellationToken);
            if (km is null)
            {
                return Fail(MovementErrors.InvalidKm());
            }
        }
        else
        {
            Error? kmError = await MovementOdometer.CheckAsync(odometerReadings, vehicleId, km.Value, date, cancellationToken);
            if (kmError is not null)
            {
                return Fail(kmError);
            }

            MovementOdometer.AddReading(odometerReadings, vehicleId, km.Value, date, OdometerSource.Maintenance);
        }

        MaintenanceRecord record = new() { VehicleId = vehicleId, Km = km.Value };
        fields.CopyTo(record);
        record.WorkshopId = await WorkshopDirectory.FindOrAddAsync(workshops, actorId, input.WorkshopName, cancellationToken);
        records.Add(record);
        foreach (MaintenanceRecordItem item in fields.NewItems(record.Id))
        {
            recordItems.Add(item);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        MaintenanceRecordOutput output = await recordReader.ReadAsync(vehicleId, record.Id, cancellationToken);

        return Result<MaintenanceRecordOutput>.Success(output);
    }

    private static Result<MaintenanceRecordOutput> Fail(Error error)
    {
        return Result<MaintenanceRecordOutput>.Failure(error);
    }
}
