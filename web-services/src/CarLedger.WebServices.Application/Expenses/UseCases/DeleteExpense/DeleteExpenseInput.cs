namespace CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;

public sealed class DeleteExpenseInput
{
    public required string ClerkUserId { get; set; }

    public required Guid ExpenseId { get; set; }
}
