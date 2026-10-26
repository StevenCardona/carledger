using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;

public sealed class DeletePolicyInputValidator : AbstractValidator<DeletePolicyInput>
{
    public DeletePolicyInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PolicyId).NotEmpty();
    }
}