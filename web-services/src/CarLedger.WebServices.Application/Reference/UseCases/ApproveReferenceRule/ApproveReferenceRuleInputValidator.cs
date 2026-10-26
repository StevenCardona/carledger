using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;

public sealed class ApproveReferenceRuleInputValidator : AbstractValidator<ApproveReferenceRuleInput>
{
    public ApproveReferenceRuleInputValidator()
    {
        RuleFor(x => x.RuleId)
            .NotEmpty()
            .WithErrorCode("RULE_ID_REQUIRED")
            .WithMessage("id de regla es obligatorio.");
    }
}
