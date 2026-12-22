namespace CarLedger.Application.Dashboard.Rules;

/// <summary>
/// Ownership and usage cost per month (KB §10). Ownership = legal monthly cost + voluntary insurance and loan or
/// leasing instalments of the last 12 months ÷ 12. Usage = average of fuel, maintenance, operation and other expenses
/// over the last 3 complete months that have any. Fines count in neither.
/// </summary>
public static class CalculateMonthlyCosts
{
    public static readonly string[] OwnershipCategories = ["insurance", "financing"];
    public static readonly string[] UsageCategories = ["fuel", "maintenance", "operation", "other"];
    public const int UsageMonths = 3;

    public static decimal? Ownership(decimal? legalMonthlyCost, IEnumerable<VehicleMoney> lastTwelveMonths)
    {
        decimal ownershipSpent = lastTwelveMonths
            .Where(item => !item.IsReceived && OwnershipCategories.Contains(item.CategoryCode))
            .Sum(item => item.Amount);
        if (legalMonthlyCost is null && ownershipSpent == 0)
        {
            return null;
        }

        decimal monthly = (legalMonthlyCost ?? 0) + decimal.Round(ownershipSpent / 12, 0);

        return monthly;
    }

    /// <summary>
    /// <paramref name="completeMonths"/> are the months before the current one, most recent first.
    /// </summary>
    public static decimal? Usage(IEnumerable<VehicleMoney> money, IEnumerable<MonthPeriod> completeMonths)
    {
        List<decimal> totals = completeMonths
            .Select(month => MoneyTotals.InMonth(money, month)
                .Where(item => !item.IsReceived && UsageCategories.Contains(item.CategoryCode))
                .Sum(item => item.Amount))
            .Where(total => total > 0)
            .Take(UsageMonths)
            .ToList();
        if (totals.Count == 0)
        {
            return null;
        }

        decimal average = decimal.Round(totals.Average(), 0);

        return average;
    }
}
