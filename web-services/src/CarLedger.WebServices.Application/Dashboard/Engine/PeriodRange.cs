namespace CarLedger.WebServices.Application.Dashboard.Engine;

/// <summary>A calendar month or year used by the dashboard and the vehicle summary.</summary>
public readonly record struct PeriodRange(string Type, int Year, int? Month, DateOnly From, DateOnly To)
{
    public const string MonthType = "month";
    public const string YearType = "year";

    private static readonly string[] SpanishMonths =
    [
        "enero", "febrero", "marzo", "abril", "mayo", "junio",
        "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"
    ];

    public bool IsMonth => Type == MonthType;

    public static PeriodRange ForMonth(int year, int month)
    {
        var from = new DateOnly(year, month, 1);
        return new PeriodRange(MonthType, year, month, from, from.AddMonths(1).AddDays(-1));
    }

    public static PeriodRange ForYear(int year) =>
        new(YearType, year, null, new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));

    /// <summary>Recognises a range that is exactly one calendar month or one calendar year.</summary>
    public static bool TryDetect(DateOnly from, DateOnly to, out PeriodRange range)
    {
        if (from.Day == 1)
        {
            var month = ForMonth(from.Year, from.Month);
            if (month.To == to)
            {
                range = month;
                return true;
            }

            if (from.Month == 1)
            {
                var year = ForYear(from.Year);
                if (year.To == to)
                {
                    range = year;
                    return true;
                }
            }
        }

        range = default;
        return false;
    }

    public PeriodRange Previous() =>
        IsMonth
            ? From.Month == 1
                ? ForMonth(From.Year - 1, 12)
                : ForMonth(From.Year, From.Month - 1)
            : ForYear(Year - 1);

    /// <summary>Spanish label used in comparison phrases: "septiembre" or "2025".</summary>
    public string Label =>
        IsMonth ? SpanishMonths[From.Month - 1] : Year.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
