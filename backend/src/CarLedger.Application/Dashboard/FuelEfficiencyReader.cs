using CarLedger.Application.Movements.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The latest km per gallon (or m³ / kWh) of each vehicle: the value of its last full tank that has one (KB §10).
/// </summary>
public class FuelEfficiencyReader(IReadOnlyRepository<FuelLog> fuelLogs)
{
    public async Task<Dictionary<Guid, decimal>> LatestAsync(IReadOnlyCollection<Guid> vehicleIds, CancellationToken cancellationToken)
    {
        var rows = await fuelLogs.Query()
            .Where(fuelLog => vehicleIds.Contains(fuelLog.VehicleId))
            .Select(fuelLog => new { fuelLog.VehicleId, fuelLog.Id, fuelLog.Km, fuelLog.Quantity, fuelLog.Unit, fuelLog.IsFullTank })
            .ToListAsync(cancellationToken);

        Dictionary<Guid, decimal> latest = [];
        foreach (var sameVehicle in rows.GroupBy(row => row.VehicleId))
        {
            List<FuelLogPoint> points = sameVehicle
                .Select(row => new FuelLogPoint(row.Id, row.Km, row.Quantity, row.Unit, row.IsFullTank))
                .ToList();
            Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach(points);
            var last = sameVehicle
                .Where(row => kmPerUnit.ContainsKey(row.Id))
                .OrderByDescending(row => row.Km)
                .FirstOrDefault();
            if (last is not null)
            {
                latest[sameVehicle.Key] = kmPerUnit[last.Id];
            }
        }

        return latest;
    }
}
