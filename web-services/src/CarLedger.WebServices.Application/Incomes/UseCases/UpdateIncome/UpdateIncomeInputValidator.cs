using CarLedger.WebServices.Application.Incomes.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;

public sealed class UpdateIncomeInputValidator : AbstractValidator<UpdateIncomeInput>
{
    public UpdateIncomeInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IncomeId).NotEmpty();
        Include(new IncomeWritableFieldsValidator());
    }
}
