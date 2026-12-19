using CarLedger.WebServices.Application.Vehicles.Summary;

namespace CarLedger.WebServices.Application.Vehicles.Models;

public sealed class MonthSummaryItem
{
    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }

    public decimal TotalExpenses { get; init; }

    public decimal TotalIncomes { get; init; }

    /// <summary>incomes − expenses (kept for compatibility); prefer <see cref="Result"/>.</summary>
    public decimal Profit { get; init; }

    public string Currency { get; init; } = "COP";

    public decimal? CostPerKm { get; init; }

    /// <summary>Alias of <see cref="TotalExpenses"/> (design VL-01 contract).</summary>
    public decimal Expenses { get; init; }

    /// <summary>Alias of <see cref="TotalIncomes"/> (design VL-01 contract).</summary>
    public decimal Incomes { get; init; }

    /// <summary>Vehicle result per design §6.6; null for a personal vehicle without incomes.</summary>
    public decimal? Result { get; init; }

    /// <summary><c>profit</c>, <c>netCost</c> or null.</summary>
    public string? ResultKind { get; init; }

    public static MonthSummaryItem FromPeriodSummary(VehiclePeriodSummary summary) =>
        new()
        {
            From = summary.From,
            To = summary.To,
            TotalExpenses = summary.TotalExpenses,
            TotalIncomes = summary.TotalIncomes,
            Profit = summary.Profit,
            Currency = summary.Currency,
            CostPerKm = summary.CostPerKm,
            Expenses = summary.TotalExpenses,
            Incomes = summary.TotalIncomes,
            Result = summary.Result,
            ResultKind = summary.ResultKind
        };
}
