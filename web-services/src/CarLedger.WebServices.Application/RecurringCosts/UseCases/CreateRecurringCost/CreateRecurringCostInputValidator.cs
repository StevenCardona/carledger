using CarLedger.WebServices.Application.RecurringCosts.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;

public sealed class CreateRecurringCostInputValidator : AbstractValidator<CreateRecurringCostInput>
{
    public CreateRecurringCostInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new RecurringCostWritableFieldsValidator());
    }
}
