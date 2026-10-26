using System.Text.Json.Serialization;

namespace CarLedger.WebServices.Application.Dashboard.Models;

public sealed class PeriodItem
{
    public required string Type { get; init; }

    public required int Year { get; init; }

    public int? Month { get; init; }

    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }
}

/// <summary>Comparison with the previous period, in pesos (never percentages).</summary>
public sealed class ComparisonItem
{
    public required bool Available { get; init; }

    public string? PreviousLabel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? ExpensesDelta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? IncomesDelta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? ResultDelta { get; init; }
}

public sealed class DashboardTotalsItem
{
    public required decimal Expenses { get; init; }

    public required decimal Incomes { get; init; }

    public decimal? Result { get; init; }

    /// <summary><c>profit</c>, <c>netCost</c> or null.</summary>
    public string? ResultKind { get; init; }

    public required int KmTotal { get; init; }

    public decimal? CostPerKm { get; init; }

    public decimal? MonthlyAverage { get; init; }

    public required ComparisonItem Comparison { get; init; }
}

public sealed class DashboardVehicleItem
{
    public required Guid VehicleId { get; init; }

    public required string Name { get; init; }

    public required string Plate { get; init; }

    public required string Use { get; init; }

    public required decimal Expenses { get; init; }

    public required decimal Incomes { get; init; }

    public decimal? Result { get; init; }

    public string? ResultKind { get; init; }

    public required int Km { get; init; }

    public decimal? CostPerKm { get; init; }

    public decimal? KmPerGallon { get; init; }

    public required bool KmPerGallonSuspect { get; init; }
}

public sealed class DashboardCategoryItem
{
    public required string Code { get; init; }

    public required string Label { get; init; }

    public required decimal Amount { get; init; }

    /// <summary>Whole percent; the list adds up to 100.</summary>
    public required int Percent { get; init; }
}

public sealed class DashboardMonthItem
{
    public required int Month { get; init; }

    public required decimal Fuel { get; init; }

    public required decimal Maintenance { get; init; }

    public required decimal Documents { get; init; }

    public required decimal Other { get; init; }
}
