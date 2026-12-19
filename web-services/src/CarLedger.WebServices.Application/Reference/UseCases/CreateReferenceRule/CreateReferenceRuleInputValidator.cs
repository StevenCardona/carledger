using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;

public sealed class CreateReferenceRuleInputValidator : AbstractValidator<CreateReferenceRuleInput>
{
    public CreateReferenceRuleInputValidator()
    {
        RuleFor(x => x.Type)
            .Must(RegulatoryRuleTypes.IsValid)
            .WithErrorCode("RULE_TYPE_INVALID")
            .WithMessage(
                "type debe ser pico_y_placa, soat_rate, tecnomecanica_rule, fuel_price o vehicle_tax_rate.");

        RuleFor(x => x.ValidFrom)
            .NotEmpty()
            .WithErrorCode("VALID_FROM_REQUIRED")
            .WithMessage("validFrom es obligatorio.");

        RuleFor(x => x)
            .Must(x => x.ValidTo is null || x.ValidTo >= x.ValidFrom)
            .WithErrorCode("VALID_TO_INVALID")
            .WithMessage("validTo no puede ser anterior a validFrom.");

        RuleFor(x => x.SourceUrl)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrWhiteSpace(x.SourceUrl));

        RuleFor(x => x.SourceHash)
            .MaximumLength(128)
            .When(x => !string.IsNullOrWhiteSpace(x.SourceHash));
    }
}
