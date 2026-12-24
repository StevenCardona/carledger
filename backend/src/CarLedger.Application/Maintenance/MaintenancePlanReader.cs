using CarLedger.Application.Dashboard;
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
using Microsoft.Extensions.Options;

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
    MaintenanceRules maintenanceRules,
    IOptions<UpcomingSettings> upcomingSettings)
{
    public async Task<MaintenancePlanOutput> ReadAsync(Guid actorId, Vehicle vehicle, CancellationToken cancellationToken)
    {
        Dictionary<Guid, MaintenancePlanOutput> byVehicle = await ReadManyAsync(actorId, [vehicle], cancellationToken);

        return byVehicle[vehicle.Id];
    }

    /// <summary>
    /// The plans of several vehicles of the acting user with a fixed number of queries.
    /// </summary>
    public async Task<Dictionary<Guid, MaintenancePlanOutput>> ReadManyAsync(
        Guid actorId,
        IReadOnlyCollection<Vehicle> wantedVehicles,
        CancellationToken cancellationToken)
    {
        DateOnly today = BogotaClock.Today();
        List<Guid> vehicleIds = wantedVehicles.Select(vehicle => vehicle.Id).ToList();
        List<MaintenanceType> types = await maintenanceTypes.Query().ToListAsync(cancellationToken);
        List<MaintenancePlanItem> stored = await planItems.Query()
            .Where(item => vehicleIds.Contains(item.VehicleId))
            .ToListAsync(cancellationToken);
        Dictionary<Guid, Dictionary<Guid, (DateOnly Date, int Km)>> lastRecords = await LastRecordsAsync(vehicleIds, cancellationToken);
        DateOnly windowStart = today.AddDays(-CalculateKmPerDay.WindowDays);
        List<(Guid VehicleId, KmReading Reading)> recentReadings = (await odometerReadings.Query()
            .Where(reading => vehicleIds.Contains(reading.VehicleId) && reading.ReadingDate >= windowStart)
            .Select(reading => new { reading.VehicleId, reading.ReadingDate, reading.Km })
            .ToListAsync(cancellationToken))
            .Select(reading => (reading.VehicleId, new KmReading(reading.ReadingDate, reading.Km)))
            .ToList();
        Dictionary<Guid, int> currentKms = await CurrentKmsAsync(vehicleIds, cancellationToken);
        int alertLeadDays = await users.Query()
            .Where(user => user.Id == actorId)
            .Select(user => user.AlertLeadDays)
            .FirstAsync(cancellationToken);

        Dictionary<Guid, MaintenancePlanOutput> byVehicle = [];
        foreach (Vehicle vehicle in wantedVehicles)
        {
            int? currentKm = currentKms.TryGetValue(vehicle.Id, out int km) ? km : null;
            decimal? kmPerDay = CalculateKmPerDay.From(recentReadings.Where(item => item.VehicleId == vehicle.Id).Select(item => item.Reading), today);
            byVehicle[vehicle.Id] = Build(
                vehicle,
                types,
                stored.Where(item => item.VehicleId == vehicle.Id).ToList(),
                lastRecords.GetValueOrDefault(vehicle.Id) ?? [],
                currentKm,
                kmPerDay,
                today,
                alertLeadDays);
        }

        return byVehicle;
    }

    private MaintenancePlanOutput Build(
        Vehicle vehicle,
        List<MaintenanceType> types,
        List<MaintenancePlanItem> stored,
        Dictionary<Guid, (DateOnly Date, int Km)> lastRecords,
        int? currentKm,
        decimal? kmPerDay,
        DateOnly today,
        int alertLeadDays)
    {
        Dictionary<string, MaintenanceType> typesByCode = types.ToDictionary(type => type.Code);
        Dictionary<Guid, MaintenanceType> typesById = types.ToDictionary(type => type.Id);
        Dictionary<Guid, MaintenancePlanItem> storedByType = stored.ToDictionary(item => item.MaintenanceTypeId);

        VehicleGroup group = vehicleRules.Types.First(type => type.Code == vehicle.Type).Group;
        Dictionary<Guid, MaintenanceInterval> references = maintenanceRules.For(group, vehicle.Service)
            .Where(reference => typesByCode.ContainsKey(reference.Type))
            .ToDictionary(reference => typesByCode[reference.Type].Id);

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
                    intervalKm, intervalMonths, lastDate, lastKm, currentKm, kmPerDay, today, alertLeadDays, upcomingSettings.Value.SoonKm))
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
    /// The latest record of each type on each vehicle (by date, then km).
    /// </summary>
    private async Task<Dictionary<Guid, Dictionary<Guid, (DateOnly Date, int Km)>>> LastRecordsAsync(
        List<Guid> vehicleIds,
        CancellationToken cancellationToken)
    {
        var done = await records.Query()
            .Where(record => vehicleIds.Contains(record.VehicleId))
            .SelectMany(record => record.Items.Select(item => new { record.VehicleId, item.MaintenanceTypeId, record.Date, record.Km }))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, Dictionary<Guid, (DateOnly Date, int Km)>> lastByVehicle = done
            .GroupBy(item => item.VehicleId)
            .ToDictionary(
                sameVehicle => sameVehicle.Key,
                sameVehicle => sameVehicle
                    .GroupBy(item => item.MaintenanceTypeId)
                    .ToDictionary(
                        sameType => sameType.Key,
                        sameType =>
                        {
                            var last = sameType.OrderByDescending(item => item.Date).ThenByDescending(item => item.Km).First();

                            return (last.Date, last.Km);
                        }));

        return lastByVehicle;
    }

    /// <summary>
    /// The current km of each vehicle: its last reading by date, then by when it was saved.
    /// </summary>
    private async Task<Dictionary<Guid, int>> CurrentKmsAsync(List<Guid> vehicleIds, CancellationToken cancellationToken)
    {
        var lastReadings = await odometerReadings.Query()
            .Where(reading => vehicleIds.Contains(reading.VehicleId))
            .GroupBy(reading => reading.VehicleId)
            .Select(sameVehicle => new
            {
                VehicleId = sameVehicle.Key,
                Km = sameVehicle
                    .OrderByDescending(reading => reading.ReadingDate)
                    .ThenByDescending(reading => reading.CreatedAt)
                    .Select(reading => reading.Km)
                    .First()
            })
            .ToListAsync(cancellationToken);

        Dictionary<Guid, int> currentKms = lastReadings.ToDictionary(reading => reading.VehicleId, reading => reading.Km);

        return currentKms;
    }
}
