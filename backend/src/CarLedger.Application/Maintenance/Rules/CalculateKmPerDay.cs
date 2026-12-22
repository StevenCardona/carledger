namespace CarLedger.Application.Maintenance.Rules;

/// <summary>
/// How much the vehicle is driven (KB §8.2): the km between the first and the last reading of the last 90 days,
/// divided by the days between them. It needs at least two readings 14 days apart; otherwise there is no usage.
/// </summary>
public static class CalculateKmPerDay
{
    public const int WindowDays = 90;
    public const int MinDaysApart = 14;

    public static decimal? From(IEnumerable<KmReading> readings, DateOnly today)
    {
        DateOnly windowStart = today.AddDays(-WindowDays);
        List<KmReading> inWindow = readings
            .Where(reading => reading.Date >= windowStart && reading.Date <= today)
            .OrderBy(reading => reading.Date)
            .ThenBy(reading => reading.Km)
            .ToList();
        if (inWindow.Count < 2)
        {
            return null;
        }

        KmReading first = inWindow[0];
        KmReading last = inWindow[^1];
        int days = last.Date.DayNumber - first.Date.DayNumber;
        int km = last.Km - first.Km;
        bool isEnoughData = days >= MinDaysApart && km > 0;
        if (!isEnoughData)
        {
            return null;
        }

        decimal kmPerDay = decimal.Round((decimal)km / days, 1);

        return kmPerDay;
    }
}
