using CarLedger.Application.Maintenance.Rules;

namespace CarLedger.Application.Dashboard.Rules;

/// <summary>
/// Km of a period (KB §10): the last reading of the period minus the base (the last reading before the period starts,
/// or else the first one of the period). Null without readings or when the result is negative.
/// </summary>
public static class CalculatePeriodKm
{
    public static int? For(IEnumerable<KmReading> readings, DateOnly from, DateOnly toExclusive)
    {
        List<KmReading> ordered = readings.OrderBy(reading => reading.Date).ThenBy(reading => reading.Km).ToList();
        List<KmReading> inPeriod = ordered.Where(reading => reading.Date >= from && reading.Date < toExclusive).ToList();
        if (inPeriod.Count == 0)
        {
            return null;
        }

        KmReading? before = ordered.LastOrDefault(reading => reading.Date < from);
        KmReading baseReading = before ?? inPeriod[0];
        int km = inPeriod[^1].Km - baseReading.Km;
        if (km < 0)
        {
            return null;
        }

        return km;
    }
}
