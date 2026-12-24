namespace CarLedger.Application.Legal.Rules;

/// <summary>
/// Legal monthly cost (KB §6.3): per document, the yearly cost is what the user paid in the last 12 months,
/// else the rule's estimate, else unknown. The sum of the known yearly costs ÷ 12, rounded to thousands.
/// Null when no document has a known cost ("Sin datos").
/// </summary>
public static class CalculateLegalMonthlyCost
{
    public static decimal? Calculate(IEnumerable<LegalCostItem> items, DateOnly today)
    {
        decimal yearlyTotal = 0;
        bool hasKnownCost = false;

        foreach (LegalCostItem item in items)
        {
            decimal? yearlyCost = YearlyCost(item, today);
            if (yearlyCost is not null)
            {
                yearlyTotal += yearlyCost.Value;
                hasKnownCost = true;
            }
        }

        if (!hasKnownCost)
        {
            return null;
        }

        decimal monthlyThousands = Math.Round(yearlyTotal / 12 / 1000, MidpointRounding.AwayFromZero);
        decimal monthlyCost = monthlyThousands * 1000;

        return monthlyCost;
    }

    private static decimal? YearlyCost(LegalCostItem item, DateOnly today)
    {
        bool isPaidInLastYear = item.LastPaidOn is not null && item.LastPaidAmount is not null && item.LastPaidOn > today.AddMonths(-12);
        if (!isPaidInLastYear)
        {
            return item.Rule.Effect.AnnualAmount;
        }

        // A payment that lasts longer than a year (taxi operation card: 2 years) is spread over its period.
        int? periodMonths = item.Rule.Effect.PeriodMonths;
        bool lastsLongerThanAYear = periodMonths is not null && periodMonths > 12;
        if (lastsLongerThanAYear)
        {
            decimal spreadCost = item.LastPaidAmount!.Value * 12 / periodMonths!.Value;

            return spreadCost;
        }

        return item.LastPaidAmount;
    }
}
