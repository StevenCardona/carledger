namespace CarLedger.Application.Dashboard;

/// <summary>
/// Sums of <see cref="VehicleMoney"/> rows.
/// </summary>
public static class MoneyTotals
{
    public static decimal Received(IEnumerable<VehicleMoney> money)
    {
        decimal total = money.Where(item => item.IsReceived).Sum(item => item.Amount);

        return total;
    }

    public static decimal Spent(IEnumerable<VehicleMoney> money)
    {
        decimal total = money.Where(item => !item.IsReceived).Sum(item => item.Amount);

        return total;
    }

    public static IEnumerable<VehicleMoney> InMonth(IEnumerable<VehicleMoney> money, MonthPeriod month)
    {
        IEnumerable<VehicleMoney> inMonth = money.Where(item => item.Year == month.Year && item.Month == month.Month);

        return inMonth;
    }
}
