using CarLedger.WebServices.Application.IncomeSchedules.Models;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;

public sealed class UpdateIncomeScheduleOutput
{
    public required IncomeScheduleItem Schedule { get; init; }
}