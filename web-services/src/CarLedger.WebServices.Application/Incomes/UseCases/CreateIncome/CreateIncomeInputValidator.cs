using CarLedger.WebServices.Application.Incomes.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public sealed class CreateIncomeInputValidator : AbstractValidator<CreateIncomeInput>
{
    public CreateIncomeInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new IncomeWritableFieldsValidator());
    }
}
