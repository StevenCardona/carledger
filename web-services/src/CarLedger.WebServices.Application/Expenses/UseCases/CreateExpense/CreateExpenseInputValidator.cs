using CarLedger.WebServices.Application.Expenses.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;

public sealed class CreateExpenseInputValidator : AbstractValidator<CreateExpenseInput>
{
    public CreateExpenseInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new ExpenseWritableFieldsValidator());
    }
}
