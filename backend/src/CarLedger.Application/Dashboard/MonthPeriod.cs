using System.Globalization;
using CarLedger.Application.Shared.Time;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// A calendar month in Bogotá: from its first day (inclusive) to the first day of the next one (exclusive).
/// </summary>
public record MonthPeriod(int Year, int Month)
{
    public const int MaxTrendMonths = 24;

    public DateOnly Start
    {
        get
        {
            return new DateOnly(Year, Month, 1);
        }
    }

    public DateOnly End
    {
        get
        {
            return Start.AddMonths(1);
        }
    }

    public MonthPeriod Previous()
    {
        DateOnly previousStart = Start.AddMonths(-1);
        MonthPeriod previous = new(previousStart.Year, previousStart.Month);

        return previous;
    }

    public MonthPeriod Plus(int months)
    {
        DateOnly start = Start.AddMonths(months);
        MonthPeriod moved = new(start.Year, start.Month);

        return moved;
    }

    public static MonthPeriod Current()
    {
        DateOnly today = BogotaClock.Today();
        MonthPeriod current = new(today.Year, today.Month);

        return current;
    }

    /// <summary>
    /// Reads <c>yyyy-MM</c>; empty means the current month.
    /// </summary>
    public static MonthPeriod? Parse(string? month)
    {
        if (string.IsNullOrWhiteSpace(month))
        {
            return Current();
        }

        bool isValid = DateOnly.TryParseExact(month.Trim() + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly start);
        if (!isValid)
        {
            return null;
        }

        MonthPeriod period = new(start.Year, start.Month);

        return period;
    }
}
