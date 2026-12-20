namespace CarLedger.Application.Shared.Time;

/// <summary>
/// Today's business date in Colombia (UTC-5, no daylight saving time).
/// </summary>
public static class BogotaClock
{
    public static DateOnly Today()
    {
        DateTime bogotaNow = DateTime.UtcNow.AddHours(-5);
        DateOnly today = DateOnly.FromDateTime(bogotaNow);

        return today;
    }
}
