using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.DeleteIncome;

public sealed class DeleteIncomeInputValidator : AbstractValidator<DeleteIncomeInput>
{
    public DeleteIncomeInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IncomeId).NotEmpty();
    }
}
