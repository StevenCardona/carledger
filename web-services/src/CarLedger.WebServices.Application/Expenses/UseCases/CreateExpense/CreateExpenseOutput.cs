using CarLedger.WebServices.Application.Expenses.Models;

namespace CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;

public sealed class CreateExpenseOutput
{
    public required ExpenseItem Expense { get; init; }
}
