namespace CarLedger.Application.Dashboard;

/// <summary>
/// The comparison with the previous month, only when its history is complete: the vehicles were already in the app
/// when that month started (KB §10).
/// </summary>
public static class PreviousMonth
{
    public static PreviousMonthOutput? Compare(
        MonthPeriod month,
        DateOnly firstAddedOn,
        IEnumerable<VehicleMoney> money,
        decimal received,
        decimal spent)
    {
        MonthPeriod previous = month.Previous();
        bool isComplete = firstAddedOn <= previous.Start;
        if (!isComplete)
        {
            return null;
        }

        List<VehicleMoney> previousMoney = MoneyTotals.InMonth(money, previous).ToList();
        decimal previousReceived = MoneyTotals.Received(previousMoney);
        decimal previousSpent = MoneyTotals.Spent(previousMoney);
        decimal previousLeftOver = previousReceived - previousSpent;
        PreviousMonthOutput output = new(
            previousReceived,
            previousSpent,
            previousLeftOver,
            received - previousReceived,
            spent - previousSpent,
            (received - spent) - previousLeftOver);

        return output;
    }
}
