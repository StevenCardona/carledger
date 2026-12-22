using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Where a fixed quota stands on a day (KB §7.3). Each quota is assumed paid on its due date; only exceptions change
/// that: not paid (all owed), partial payment (the rest owed), not applicable (nothing due, not counted). Paused
/// periods are not due. Payments of debt and write-offs lower the balance. With a total, periods stop at quota M.
/// </summary>
public static class CalculateQuotaStanding
{
    public static QuotaStanding On(QuotaPlan plan, IReadOnlyList<QuotaEvent> events, DateOnly today)
    {
        DateOnly lastDay = plan.EndDate is not null && plan.EndDate < today ? plan.EndDate.Value : today;
        List<DateOnly> dueDates = CalculateQuotaDueDates.Until(plan, lastDay);
        Dictionary<DateOnly, QuotaEvent> exceptions = events
            .Where(item => item.Type is QuotaEntryType.NotPaid or QuotaEntryType.PartialPayment or QuotaEntryType.NotApplicable)
            .OrderBy(item => item.CreatedAt)
            .GroupBy(item => item.Date)
            .ToDictionary(group => group.Key, group => group.Last());

        List<QuotaPeriod> periods = [];
        List<QuotaPayment> payments = [];
        int counted = 0;
        foreach (DateOnly dueDate in dueDates)
        {
            decimal amount = AmountOn(plan, events, dueDate);
            if (IsPaused(events, dueDate))
            {
                periods.Add(new QuotaPeriod(dueDate, null, amount, 0, 0, QuotaPeriodState.Paused));
                continue;
            }

            exceptions.TryGetValue(dueDate, out QuotaEvent? exception);
            if (exception?.Type == QuotaEntryType.NotApplicable)
            {
                periods.Add(new QuotaPeriod(dueDate, null, amount, 0, 0, QuotaPeriodState.NotApplicable));
                continue;
            }

            bool isTotalReached = plan.TotalQuotas is not null && counted >= plan.TotalQuotas;
            if (isTotalReached)
            {
                break;
            }

            counted++;
            QuotaPeriod period = PeriodFor(dueDate, counted, amount, exception);
            periods.Add(period);
            if (period.Paid > 0)
            {
                payments.Add(new QuotaPayment(dueDate, period.Paid));
            }
        }

        List<QuotaEvent> debtEvents = events
            .Where(item => item.Date <= today && item.Type is QuotaEntryType.DebtPayment or QuotaEntryType.Forgiveness)
            .ToList();
        foreach (QuotaEvent debtPayment in debtEvents.Where(item => item.Type == QuotaEntryType.DebtPayment))
        {
            payments.Add(new QuotaPayment(debtPayment.Date, debtPayment.Amount ?? 0));
        }

        decimal owed = periods.Sum(period => period.Owed);
        decimal reductions = debtEvents.Sum(item => item.Amount ?? 0);
        decimal balance = owed - reductions;
        List<DateOnly> owedDates = OwedDatesAfter(periods, reductions);
        bool isComplete = plan.TotalQuotas is not null && counted >= plan.TotalQuotas;
        decimal currentAmount = AmountOn(plan, events, today);

        QuotaStanding standing = new(
            periods,
            payments.OrderBy(payment => payment.Date).ToList(),
            balance,
            owedDates,
            counted,
            isComplete,
            currentAmount);

        return standing;
    }

    /// <summary>
    /// The amount of a quota on a date: the last amount change on or before it, or the starting amount.
    /// </summary>
    public static decimal AmountOn(QuotaPlan plan, IReadOnlyList<QuotaEvent> events, DateOnly date)
    {
        QuotaEvent? change = events
            .Where(item => item.Type == QuotaEntryType.AmountChange && item.Date <= date)
            .OrderBy(item => item.Date)
            .ThenBy(item => item.CreatedAt)
            .LastOrDefault();

        decimal amount = change?.Amount ?? plan.StartingAmount;

        return amount;
    }

    /// <summary>
    /// Paused on a date when the last pause or resume on or before it is a pause.
    /// </summary>
    public static bool IsPaused(IReadOnlyList<QuotaEvent> events, DateOnly date)
    {
        QuotaEvent? last = events
            .Where(item => item.Type is QuotaEntryType.Pause or QuotaEntryType.Resume && item.Date <= date)
            .OrderBy(item => item.Date)
            .ThenBy(item => item.CreatedAt)
            .LastOrDefault();

        bool isPaused = last?.Type == QuotaEntryType.Pause;

        return isPaused;
    }

    private static QuotaPeriod PeriodFor(DateOnly dueDate, int number, decimal amount, QuotaEvent? exception)
    {
        if (exception?.Type == QuotaEntryType.NotPaid)
        {
            return new QuotaPeriod(dueDate, number, amount, 0, amount, QuotaPeriodState.NotPaid);
        }

        if (exception?.Type == QuotaEntryType.PartialPayment)
        {
            decimal paid = Math.Min(exception.Amount ?? 0, amount);

            return new QuotaPeriod(dueDate, number, amount, paid, amount - paid, QuotaPeriodState.PartlyPaid);
        }

        return new QuotaPeriod(dueDate, number, amount, amount, 0, QuotaPeriodState.Paid);
    }

    private static List<DateOnly> OwedDatesAfter(List<QuotaPeriod> periods, decimal reductions)
    {
        List<DateOnly> owedDates = [];
        decimal remaining = reductions;
        foreach (QuotaPeriod period in periods.Where(period => period.Owed > 0))
        {
            if (remaining >= period.Owed)
            {
                remaining -= period.Owed;
                continue;
            }

            owedDates.Add(period.DueDate);
            remaining = 0;
        }

        return owedDates;
    }
}
