using CarLedger.WebServices.Application.Expenses.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;

public sealed class UpdateExpenseInputValidator : AbstractValidator<UpdateExpenseInput>
{
    public UpdateExpenseInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ExpenseId).NotEmpty();
        Include(new ExpenseWritableFieldsValidator());
    }
}
