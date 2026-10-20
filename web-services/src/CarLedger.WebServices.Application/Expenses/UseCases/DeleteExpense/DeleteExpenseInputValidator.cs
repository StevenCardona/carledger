using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;

public sealed class DeleteExpenseInputValidator : AbstractValidator<DeleteExpenseInput>
{
    public DeleteExpenseInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ExpenseId).NotEmpty();
    }
}
