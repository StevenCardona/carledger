namespace CarLedger.WebServices.Application.Vehicles.Summary;

/// <summary>
/// Deterministic vehicle summary for a closed date range (DDS formulas).
/// </summary>
public sealed class VehiclePeriodSummary
{
    public required DateOnly From { get; init; }

    public required DateOnly To { get; init; }

    public decimal TotalExpenses { get; init; }

    public decimal TotalIncomes { get; init; }

    public decimal Profit { get; init; }

    public string Currency { get; init; } = "COP";

    public int KmDriven { get; init; }

    public decimal? CostPerKm { get; init; }

    public decimal? FuelConsumptionKmPerGallon { get; init; }
}
