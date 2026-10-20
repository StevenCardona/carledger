using CarLedger.WebServices.Application.RecurringCosts.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;

public sealed class UpdateRecurringCostInputValidator : AbstractValidator<UpdateRecurringCostInput>
{
    public UpdateRecurringCostInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.RecurringCostId).NotEmpty();
        Include(new RecurringCostWritableFieldsValidator());
    }
}
