using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// The due dates of a quota from its start up to a day (decision 2 of BC-10): daily = each applicable day; weekly
/// and biweekly = every 7 or 14 days from the start; monthly = the start's day each month, or the month's last day.
/// </summary>
public static class CalculateQuotaDueDates
{
    public static List<DateOnly> Until(QuotaPlan plan, DateOnly lastDay)
    {
        List<DateOnly> dueDates = [];
        if (lastDay < plan.StartDate)
        {
            return dueDates;
        }

        if (plan.Frequency == QuotaFrequency.Daily)
        {
            for (DateOnly day = plan.StartDate; day <= lastDay; day = day.AddDays(1))
            {
                if (plan.ApplicableDays.HasFlag(DayFlag(day)))
                {
                    dueDates.Add(day);
                }
            }

            return dueDates;
        }

        for (int index = 0; ; index++)
        {
            DateOnly dueDate = plan.Frequency switch
            {
                QuotaFrequency.Weekly => plan.StartDate.AddDays(7 * index),
                QuotaFrequency.Biweekly => plan.StartDate.AddDays(14 * index),
                _ => plan.StartDate.AddMonths(index)
            };
            if (dueDate > lastDay)
            {
                break;
            }

            dueDates.Add(dueDate);
        }

        return dueDates;
    }

    public static WeekDays DayFlag(DateOnly day)
    {
        int mondayFirst = ((int)day.DayOfWeek + 6) % 7;
        WeekDays flag = (WeekDays)(1 << mondayFirst);

        return flag;
    }
}
