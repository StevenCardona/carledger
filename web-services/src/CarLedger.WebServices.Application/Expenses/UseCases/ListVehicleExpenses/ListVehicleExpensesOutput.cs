using CarLedger.WebServices.Application.Expenses.Models;

namespace CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;

public sealed class ListVehicleExpensesOutput
{
    public required IReadOnlyList<ExpenseItem> Items { get; init; }
}
