using CarLedger.WebServices.Application.IncomeSchedules.Models;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;

public sealed class CreateIncomeScheduleOutput
{
    public required IncomeScheduleItem Schedule { get; init; }
}