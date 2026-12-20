namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// The informative value of a vehicle today (KB §10): straight line over the purchase price, by whole months since
/// the purchase date, never below the residual value. Without price and date there is no estimate. It never enters a
/// result, a total or the dashboard.
/// </summary>
public static class EstimateVehicleValue
{
    public static decimal? Estimate(decimal? purchasePrice, DateOnly? purchaseDate, DateOnly today, DepreciationRules rules)
    {
        if (purchasePrice is null || purchaseDate is null)
        {
            return null;
        }

        int months = WholeMonthsBetween(purchaseDate.Value, today);
        decimal years = months / 12m;
        decimal lost = purchasePrice.Value * rules.AnnualRatePercent / 100m * years;
        decimal residual = purchasePrice.Value * rules.ResidualPercent / 100m;
        decimal value = Math.Max(purchasePrice.Value - lost, residual);
        decimal rounded = Math.Round(value, 0, MidpointRounding.AwayFromZero);

        return rounded;
    }

    private static int WholeMonthsBetween(DateOnly from, DateOnly to)
    {
        int months = (to.Year - from.Year) * 12 + to.Month - from.Month;
        if (to.Day < from.Day)
        {
            months--;
        }

        return Math.Max(months, 0);
    }
}
