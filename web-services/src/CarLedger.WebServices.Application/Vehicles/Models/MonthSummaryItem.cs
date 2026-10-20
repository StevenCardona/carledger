namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class MonthSummaryItem
{
    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }

    public decimal TotalExpenses { get; init; }

    public decimal TotalIncomes { get; init; }

    public decimal Profit { get; init; }

    public string Currency { get; init; } = "COP";

    public decimal? CostPerKm { get; init; }

    public static MonthSummaryItem StubForCurrentMonth()
    {
        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        return new MonthSummaryItem
        {
            From = from,
            To = to,
            TotalExpenses = 0,
            TotalIncomes = 0,
            Profit = 0,
            Currency = "COP",
            CostPerKm = null
        };
    }
}
