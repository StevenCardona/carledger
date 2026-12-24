using CarLedger.Application.Shared.Alerts;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Dashboard;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard.UseCases.GetTip;

/// <summary>
/// The one tip to show (KB §16.1), by simple rules in this order: a quota someone owes the user, a SOAT due soon or
/// overdue, a vehicle with one full tank (a second one gives its km per gallon), a vehicle not in the user's name.
/// Tips the user closed are skipped.
/// </summary>
public class GetTipUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<DismissedTip> dismissedTips,
    UpcomingReader upcomingReader)
{
    public async Task<TipsOutput> ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        HashSet<string> dismissed = (await dismissedTips.Query()
            .Where(tip => tip.UserId == actorId)
            .Select(tip => tip.TipKey)
            .ToListAsync(cancellationToken))
            .ToHashSet();
        var active = await vehicles.Query()
            .Where(vehicle => vehicle.UserId == actorId && vehicle.Status == VehicleStatus.Active)
            .OrderBy(vehicle => vehicle.CreatedAt)
            .Select(vehicle => new { vehicle.Id, vehicle.Plate, vehicle.LineName, vehicle.IsInUserName })
            .ToListAsync(cancellationToken);
        Dictionary<Guid, string> lineNames = active.ToDictionary(vehicle => vehicle.Id, vehicle => vehicle.LineName);

        List<TipOutput> candidates = [];
        List<UpcomingItemOutput> upcoming = await upcomingReader.ReadAsync(actorId, cancellationToken);
        foreach (UpcomingItemOutput item in upcoming.Where(item => item.Kind == UpcomingKind.Quota && item.QuotaDirection == QuotaDirection.Incoming))
        {
            candidates.Add(new TipOutput(
                $"quota-overdue:{item.FixedQuotaId}:{item.DueDate:yyyy-MM-dd}",
                TipKind.QuotaOverdue,
                item.VehicleId,
                item.Plate,
                null,
                item.DueDate,
                item.PersonName,
                item.Amount));
        }

        IEnumerable<UpcomingItemOutput> soats = upcoming.Where(item => item.ObligationType == ObligationType.Soat
            && item.Status is ObligationStatus.Overdue or ObligationStatus.DueSoon);
        foreach (UpcomingItemOutput item in soats)
        {
            candidates.Add(new TipOutput(
                $"soat-soon:{item.VehicleId}:{item.DueDate:yyyy-MM-dd}",
                TipKind.SoatSoon,
                item.VehicleId,
                item.Plate,
                lineNames.GetValueOrDefault(item.VehicleId ?? Guid.Empty),
                item.DueDate,
                null,
                null));
        }

        List<Guid> vehicleIds = active.Select(vehicle => vehicle.Id).ToList();
        List<Guid> withOneFullTank = await fuelLogs.Query()
            .Where(fuelLog => vehicleIds.Contains(fuelLog.VehicleId) && fuelLog.IsFullTank)
            .GroupBy(fuelLog => fuelLog.VehicleId)
            .Where(group => group.Count() == 1)
            .Select(group => group.Key)
            .ToListAsync(cancellationToken);
        foreach (var vehicle in active.Where(vehicle => withOneFullTank.Contains(vehicle.Id)))
        {
            candidates.Add(new TipOutput($"second-full-tank:{vehicle.Id}", TipKind.SecondFullTank, vehicle.Id, vehicle.Plate, vehicle.LineName, null, null, null));
        }

        foreach (var vehicle in active.Where(vehicle => vehicle.IsInUserName == false))
        {
            candidates.Add(new TipOutput($"not-in-name:{vehicle.Id}", TipKind.NotInUserName, vehicle.Id, vehicle.Plate, vehicle.LineName, null, null, null));
        }

        TipOutput? tip = candidates.FirstOrDefault(candidate => !dismissed.Contains(candidate.Key));
        TipsOutput output = new(tip);

        return output;
    }
}
