using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// The current kilometres of a vehicle are the last reading by date (then by when it was saved), not the highest:
/// after a correction (a new dashboard) the last one is lower than an older one.
/// </summary>
public static class OdometerQueries
{
    public static async Task<int?> LastKmAsync(
        IReadOnlyRepository<OdometerReading> odometerReadings,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        int? lastKm = await odometerReadings.Query()
            .Where(reading => reading.VehicleId == vehicleId)
            .OrderByDescending(reading => reading.ReadingDate)
            .ThenByDescending(reading => reading.CreatedAt)
            .Select(reading => (int?)reading.Km)
            .FirstOrDefaultAsync(cancellationToken);

        return lastKm;
    }
}
