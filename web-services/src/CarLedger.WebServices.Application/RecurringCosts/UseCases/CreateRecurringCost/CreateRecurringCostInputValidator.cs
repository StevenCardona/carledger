using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;

public sealed class CreateRecurringCostInputValidator : AbstractValidator<CreateRecurringCostInput>
{
    public CreateRecurringCostInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Category)
            .Must(RecurringCostCategories.IsValid)
            .WithErrorCode("CATEGORY_INVALID")
            .WithMessage("category must be soat, technomechanical, tax, or insurance.");
        RuleFor(x => x.EstimatedAmount)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Estimated amount must be greater than or equal to 0.");
        RuleFor(x => x.Currency).MaximumLength(3).When(x => x.Currency is not null);
        RuleFor(x => x.DueDate).NotEmpty();
        RuleFor(x => x.Frequency)
            .Must(RecurringCostFrequencies.IsValid)
            .WithErrorCode("FREQUENCY_INVALID")
            .WithMessage("frequency must be yearly, monthly, or once.");
    }
}
