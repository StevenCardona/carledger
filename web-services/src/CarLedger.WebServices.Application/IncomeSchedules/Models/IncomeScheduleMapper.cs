using CarLedger.WebServices.Domain.Entities.Incomes;

namespace CarLedger.WebServices.Application.IncomeSchedules.Models;

internal static class IncomeScheduleMapper
{
    public static IncomeScheduleItem ToItem(IncomeSchedule schedule) =>
        new()
        {
            Id = schedule.Id,
            VehicleId = schedule.VehicleId,
            Amount = schedule.Amount.Amount,
            Currency = schedule.Amount.Currency,
            Description = schedule.Description,
            Frequency = schedule.Frequency,
            IncludeSundays = schedule.IncludeSundays,
            StartsOn = schedule.StartsOn,
            EndsOn = schedule.EndsOn,
            LastGeneratedOn = schedule.LastGeneratedOn,
            Status = schedule.Status
        };
}