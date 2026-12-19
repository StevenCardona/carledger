namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;

public sealed class GetVehicleAnnualCostOutput
{
    public required decimal AnnualEstimate { get; init; }

    public required decimal MonthlyReserve { get; init; }

    public required string Currency { get; init; }

    public required IReadOnlyList<AnnualCostBreakdownItem> Breakdown { get; init; }
}

public sealed class AnnualCostBreakdownItem
{
    public required string Code { get; init; }

    public required string Label { get; init; }

    public required decimal Annual { get; init; }

    /// <summary>history | pending | policy | reference</summary>
    public required string Source { get; init; }
}
