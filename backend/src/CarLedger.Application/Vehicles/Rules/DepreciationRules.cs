namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// The content of <c>rules/depreciation.json</c>: straight line over the purchase price, never below the residual value.
/// </summary>
public class DepreciationRules
{
    public string Method { get; set; } = "StraightLine";

    /// <summary>
    /// Share of the purchase price lost each year (10 = 10 %).
    /// </summary>
    public decimal AnnualRatePercent { get; set; } = 10m;

    /// <summary>
    /// Share of the purchase price the estimate never goes below (0 = it can reach zero).
    /// </summary>
    public decimal ResidualPercent { get; set; }
}
