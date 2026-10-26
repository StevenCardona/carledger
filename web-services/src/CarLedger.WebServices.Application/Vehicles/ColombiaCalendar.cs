namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>Calendar helpers for Colombia (America/Bogota).</summary>
internal static class ColombiaCalendar
{
    private static readonly TimeZoneInfo Zone = ResolveZone();

    public static DateOnly Today()
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);
        return DateOnly.FromDateTime(local);
    }

    public static DateOnly ToDate(DateTimeOffset instant)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(instant.UtcDateTime, Zone);
        return DateOnly.FromDateTime(local);
    }

    public static (DateOnly From, DateOnly To) CurrentMonthRange()
    {
        var today = Today();
        var from = new DateOnly(today.Year, today.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        return (from, to);
    }

    private static TimeZoneInfo ResolveZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "SA Pacific Standard Time" : "America/Bogota");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.CreateCustomTimeZone(
                "America/Bogota",
                TimeSpan.FromHours(-5),
                "America/Bogota",
                "America/Bogota");
        }
    }
}
