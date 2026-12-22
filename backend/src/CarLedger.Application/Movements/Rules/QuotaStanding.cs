namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Where a quota stands on a day: its periods so far, what was really paid and when, the balance (what is owed after
/// payments of debt and write-offs), the due dates still owed (oldest paid first), "quota N of M" and today's amount.
/// </summary>
public record QuotaStanding(
    IReadOnlyList<QuotaPeriod> Periods,
    IReadOnlyList<QuotaPayment> Payments,
    decimal Balance,
    IReadOnlyList<DateOnly> OwedDates,
    int QuotasCounted,
    bool IsComplete,
    decimal CurrentAmount)
{
    public decimal PaidBetween(DateOnly from, DateOnly to)
    {
        decimal paid = Payments
            .Where(payment => payment.Date >= from && payment.Date <= to)
            .Sum(payment => payment.Amount);

        return paid;
    }
}
