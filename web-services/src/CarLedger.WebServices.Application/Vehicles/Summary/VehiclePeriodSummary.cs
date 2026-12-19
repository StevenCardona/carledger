using System.Text.Json.Serialization;
using CarLedger.WebServices.Application.Dashboard.Models;
using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>
/// Deterministic vehicle summary for a closed date range (design §6.6, same engine as the dashboard).
/// </summary>
public sealed class VehiclePeriodSummary
{
    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }

    public decimal TotalExpenses { get; init; }

    public decimal TotalIncomes { get; init; }

    /// <summary>incomes − expenses (kept for compatibility); see <see cref="Result"/> for the design value.</summary>
    public decimal Profit { get; init; }

    public string Currency { get; init; } = "COP";

    public int KmDriven { get; init; }

    public decimal? CostPerKm { get; init; }

    /// <summary>Alias of <see cref="KmPerGallon"/> (kept for compatibility).</summary>
    public decimal? FuelConsumptionKmPerGallon { get; init; }

    /// <summary><c>personal</c> or <c>work</c>.</summary>
    public string Use { get; init; } = "personal";

    /// <summary><c>personal</c>, <c>withIncome</c> or <c>work</c>.</summary>
    public string DisplayMode { get; init; } = "personal";

    public decimal? KmPerGallon { get; init; }

    public bool KmPerGallonSuspect { get; init; }

    public decimal? Result { get; init; }

    /// <summary><c>profit</c>, <c>netCost</c> or null.</summary>
    public string? ResultKind { get; init; }

    public decimal? MonthlyAverage { get; init; }

    /// <summary>Null when the range is not exactly one calendar month or year.</summary>
    public ComparisonItem? Comparison { get; init; }

    /// <summary>
    /// Vehicle health (design B-10); set only by the vehicle summary use case and omitted when the
    /// vehicle has fewer than 6 months of maintenance history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VehicleHealthItem? Health { get; set; }
}
