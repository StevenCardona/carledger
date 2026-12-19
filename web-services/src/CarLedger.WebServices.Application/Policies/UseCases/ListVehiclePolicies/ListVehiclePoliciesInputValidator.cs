using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;

public sealed class ListVehiclePoliciesInputValidator : AbstractValidator<ListVehiclePoliciesInput>
{
    public ListVehiclePoliciesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}