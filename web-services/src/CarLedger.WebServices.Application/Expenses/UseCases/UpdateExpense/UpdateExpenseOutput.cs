using CarLedger.WebServices.Application.Expenses.Models;

namespace CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;

public sealed class UpdateExpenseOutput
{
    public required ExpenseItem Expense { get; init; }
}
