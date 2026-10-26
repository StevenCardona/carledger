using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;

public sealed class ListReferenceRulesInputValidator : AbstractValidator<ListReferenceRulesInput>
{
    public ListReferenceRulesInputValidator()
    {
        RuleFor(x => x.Type)
            .Must(type => type is null || RegulatoryRuleTypes.IsValid(type))
            .WithErrorCode("RULE_TYPE_INVALID")
            .WithMessage(
                "type debe ser pico_y_placa, soat_rate, tecnomecanica_rule, fuel_price o vehicle_tax_rate.");
    }
}
