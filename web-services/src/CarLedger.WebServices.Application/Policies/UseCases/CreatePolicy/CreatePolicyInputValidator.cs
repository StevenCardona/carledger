using CarLedger.WebServices.Application.Policies.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;

public sealed class CreatePolicyInputValidator : AbstractValidator<CreatePolicyInput>
{
    public CreatePolicyInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new PolicyWritableFieldsValidator());
    }
}