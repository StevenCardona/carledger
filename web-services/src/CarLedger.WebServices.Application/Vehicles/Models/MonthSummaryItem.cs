using CarLedger.WebServices.Application.Vehicles.Summary;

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

    public static MonthSummaryItem FromPeriodSummary(VehiclePeriodSummary summary) =>
        new()
        {
            From = summary.From,
            To = summary.To,
            TotalExpenses = summary.TotalExpenses,
            TotalIncomes = summary.TotalIncomes,
            Profit = summary.Profit,
            Currency = summary.Currency,
            CostPerKm = summary.CostPerKm
        };
}
