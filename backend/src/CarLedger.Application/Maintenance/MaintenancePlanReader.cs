using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// Builds a vehicle's plan (KB §8.2) on read: the reference items of its group from <c>rules/maintenance.json</c>,
/// with the user's changes stored in <c>maintenance_plan_items</c> on top. Nothing is written here.
/// </summary>
public class MaintenancePlanReader(
    IReadOnlyRepository<MaintenanceType> maintenanceTypes,
    IReadOnlyRepository<MaintenancePlanItem> planItems,
    IReadOnlyRepository<MaintenanceRecord> records,
    IReadOnlyRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<User> users,
    VehicleRules vehicleRules,
    MaintenanceRules maintenanceRules)
{
    public async Task<MaintenancePlanOutput> ReadAsync(Guid actorId, Vehicle vehicle, CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        List<MaintenanceType> types = await maintenanceTypes.Query().ToListAsync(cancellationToken);
        Dictionary<string, MaintenanceType> typesByCode = types.ToDictionary(type => type.Code);
        Dictionary<Guid, MaintenanceType> typesById = types.ToDictionary(type => type.Id);

        List<MaintenancePlanItem> stored = await planItems.Query()
            .Where(item => item.VehicleId == vehicle.Id)
            .ToListAsync(cancellationToken);
        Dictionary<Guid, MaintenancePlanItem> storedByType = stored.ToDictionary(item => item.MaintenanceTypeId);

        VehicleGroup group = vehicleRules.Types.First(type => type.Code == vehicle.Type).Group;
        Dictionary<Guid, MaintenanceInterval> references = maintenanceRules.For(group, vehicle.Service)
            .Where(reference => typesByCode.ContainsKey(reference.Type))
            .ToDictionary(reference => typesByCode[reference.Type].Id);

        Dictionary<Guid, (DateOnly Date, int Km)> lastRecords = await LastRecordsAsync(vehicle.Id, cancellationToken);
        int? currentKm = await OdometerQueries.LastKmAsync(odometerReadings, vehicle.Id, cancellationToken);
        decimal? kmPerDay = await KmPerDayAsync(vehicle.Id, today, cancellationToken);
        int alertLeadDays = await users.Query()
            .Where(user => user.Id == actorId)
            .Select(user => user.AlertLeadDays)
            .FirstAsync(cancellationToken);

        List<MaintenancePlanItemOutput> items = [];
        IEnumerable<Guid> typeIds = references.Keys.Union(storedByType.Keys);
        foreach (Guid typeId in typeIds)
        {
            MaintenanceType type = typesById[typeId];
            MaintenanceInterval? reference = references.GetValueOrDefault(typeId);
            MaintenancePlanItem? custom = storedByType.GetValueOrDefault(typeId);
            int? intervalKm = custom is null ? reference?.Km : custom.IntervalKm;
            int? intervalMonths = custom is null ? reference?.Months : custom.IntervalMonths;
            bool isActive = custom?.IsActive ?? true;

            DateOnly? lastDate = null;
            int? lastKm = null;
            MaintenanceLastSource? lastSource = null;
            if (lastRecords.TryGetValue(typeId, out (DateOnly Date, int Km) lastRecord))
            {
                lastDate = lastRecord.Date;
                lastKm = lastRecord.Km;
                lastSource = MaintenanceLastSource.Record;
            }
            else if (custom?.LastDoneDate is not null || custom?.LastDoneKm is not null)
            {
                lastDate = custom.LastDoneDate;
                lastKm = custom.LastDoneKm;
                lastSource = MaintenanceLastSource.Entered;
            }

            MaintenanceDue due = isActive
                ? CalculateMaintenanceDue.For(new MaintenanceDueInput(
                    intervalKm, intervalMonths, lastDate, lastKm, currentKm, kmPerDay, today, alertLeadDays))
                : new MaintenanceDue(null, null, null, null, null, ObligationStatus.NoData);

            items.Add(new MaintenancePlanItemOutput(
                typeId,
                type.Code,
                type.Name,
                intervalKm,
                intervalMonths,
                isActive,
                custom is not null,
                lastDate,
                lastKm,
                lastSource,
                due.DueKm,
                due.RemainingKm,
                due.DueDate,
                due.EstimatedDate,
                due.NextDate,
                due.Status));
        }

        List<MaintenancePlanItemOutput> ordered = items
            .OrderByDescending(item => item.IsActive)
            .ThenBy(item => item.Status)
            .ThenBy(item => item.NextDate ?? DateOnly.MaxValue)
            .ThenBy(item => typesById[item.MaintenanceTypeId].SortOrder)
            .ToList();
        MaintenancePlanOutput output = new(vehicle.Id, maintenanceRules.Note, currentKm, kmPerDay, ordered);

        return output;
    }

    /// <summary>
    /// The latest record of each type on the vehicle (by date, then km).
    /// </summary>
    private async Task<Dictionary<Guid, (DateOnly Date, int Km)>> LastRecordsAsync(Guid vehicleId, CancellationToken cancellationToken)
    {
        var done = await records.Query()
            .Where(record => record.VehicleId == vehicleId)
            .SelectMany(record => record.Items.Select(item => new { item.MaintenanceTypeId, record.Date, record.Km }))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, (DateOnly Date, int Km)> lastByType = done
            .GroupBy(item => item.MaintenanceTypeId)
            .ToDictionary(
                sameType => sameType.Key,
                sameType =>
                {
                    var last = sameType.OrderByDescending(item => item.Date).ThenByDescending(item => item.Km).First();

                    return (last.Date, last.Km);
                });

        return lastByType;
    }

    private async Task<decimal?> KmPerDayAsync(Guid vehicleId, DateOnly today, CancellationToken cancellationToken)
    {
        DateOnly windowStart = today.AddDays(-CalculateKmPerDay.WindowDays);
        List<KmReading> readings = await odometerReadings.Query()
            .Where(reading => reading.VehicleId == vehicleId && reading.ReadingDate >= windowStart)
            .Select(reading => new KmReading(reading.ReadingDate, reading.Km))
            .ToListAsync(cancellationToken);

        decimal? kmPerDay = CalculateKmPerDay.From(readings, today);

        return kmPerDay;
    }
}
