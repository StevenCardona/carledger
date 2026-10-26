using CarLedger.WebServices.Application.IncomeSchedules.Validation;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.IncomeSchedules;

internal static class IncomeScheduleWriter
{
    /// <summary>Returns a 422 message when a business rule fails; otherwise mutates the schedule.</summary>
    public static Message? Apply(IncomeSchedule schedule, IIncomeScheduleWritableFields fields)
    {
        if (fields.EndsOn is DateOnly endsOn && endsOn < fields.StartsOn)
        {
            return new Message(
                "SCHEDULE_DATES_INVALID",
                "La fecha final no puede ser anterior a la fecha de inicio.");
        }

        schedule.Amount = new Money(
            fields.Amount,
            string.IsNullOrWhiteSpace(fields.Currency) ? Money.DefaultCurrency : fields.Currency);
        schedule.Description = string.IsNullOrWhiteSpace(fields.Description)
            ? null
            : fields.Description.Trim();
        schedule.Frequency = IncomeScheduleFrequencies.Normalize(fields.Frequency);
        schedule.IncludeSundays = fields.IncludeSundays ?? true;
        schedule.StartsOn = fields.StartsOn;
        schedule.EndsOn = fields.EndsOn;
        return null;
    }
}