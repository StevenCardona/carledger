using FluentValidation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;

public sealed class ListVehicleRecurringCostsInputValidator
    : AbstractValidator<ListVehicleRecurringCostsInput>
{
    public ListVehicleRecurringCostsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
