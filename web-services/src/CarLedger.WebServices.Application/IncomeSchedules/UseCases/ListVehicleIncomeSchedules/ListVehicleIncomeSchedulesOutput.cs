using CarLedger.WebServices.Application.IncomeSchedules.Models;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;

public sealed class ListVehicleIncomeSchedulesOutput
{
    public required IReadOnlyList<IncomeScheduleItem> Items { get; init; }
}