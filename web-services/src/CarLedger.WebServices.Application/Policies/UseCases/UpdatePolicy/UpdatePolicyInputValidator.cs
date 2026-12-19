using CarLedger.WebServices.Application.Policies.Validation;
using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.UpdatePolicy;

public sealed class UpdatePolicyInputValidator : AbstractValidator<UpdatePolicyInput>
{
    public UpdatePolicyInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PolicyId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(InsurancePolicyStatuses.IsValid)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithErrorCode("POLICY_STATUS_INVALID")
            .WithMessage("El estado debe ser active, expired o cancelled.");
        Include(new PolicyWritableFieldsValidator());
    }
}