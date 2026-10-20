using CarLedger.WebServices.Application.Incomes.Models;

namespace CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;

public sealed class ListVehicleIncomesOutput
{
    public required IReadOnlyList<IncomeItem> Items { get; init; }
}
