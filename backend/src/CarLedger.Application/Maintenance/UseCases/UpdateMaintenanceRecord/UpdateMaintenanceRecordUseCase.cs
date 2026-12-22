using CarLedger.Application.Movements;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance.UseCases.UpdateMaintenanceRecord;

/// <summary>
/// Edits a maintenance record: every field but the km and the date; the items are replaced.
/// </summary>
public class UpdateMaintenanceRecordUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<MaintenanceRecord> records,
    IRepository<MaintenanceRecordItem> recordItems,
    IRepository<Workshop> workshops,
    IReadOnlyRepository<MaintenanceType> maintenanceTypes,
    IUnitOfWork unitOfWork,
    MaintenanceRecordReader recordReader)
{
    public async Task<Result<MaintenanceRecordOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        Guid recordId,
        UpdateMaintenanceRecordInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Fail(VehicleErrors.NotFound());
        }

        MaintenanceRecord? record = await records.GetByIdAsync(recordId, cancellationToken);
        if (record is null || record.VehicleId != vehicleId)
        {
            return Fail(MaintenanceErrors.NotFound());
        }

        DateOnly date = input.Date ?? record.Date;
        if (date != record.Date)
        {
            return Fail(MovementErrors.DateLocked());
        }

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

        fields.CopyTo(record);
        record.WorkshopId = await WorkshopDirectory.FindOrAddAsync(workshops, actorId, input.WorkshopName, cancellationToken);

        List<Guid> oldItemIds = await recordItems.Query()
            .Where(item => item.MaintenanceRecordId == recordId)
            .Select(item => item.Id)
            .ToListAsync(cancellationToken);
        foreach (Guid oldItemId in oldItemIds)
        {
            MaintenanceRecordItem oldItem = (await recordItems.GetByIdAsync(oldItemId, cancellationToken))!;
            recordItems.Remove(oldItem);
        }

        foreach (MaintenanceRecordItem newItem in fields.NewItems(recordId))
        {
            recordItems.Add(newItem);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        MaintenanceRecordOutput output = await recordReader.ReadAsync(vehicleId, recordId, cancellationToken);

        return Result<MaintenanceRecordOutput>.Success(output);
    }

    private static Result<MaintenanceRecordOutput> Fail(Error error)
    {
        return Result<MaintenanceRecordOutput>.Failure(error);
    }
}
