using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public sealed class CreateIncomeInputValidator : AbstractValidator<CreateIncomeInput>
{
    public CreateIncomeInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Amount must be greater than 0.");
        RuleFor(x => x.Currency).MaximumLength(3).When(x => x.Currency is not null);
        RuleFor(x => x.Period)
            .Must(IncomePeriods.IsValid)
            .WithErrorCode("PERIOD_INVALID")
            .WithMessage("period must be daily, weekly, monthly, or contract.");
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Odometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be greater than or equal to 0.")
            .When(x => x.Odometer is not null);
    }
}
