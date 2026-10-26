using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.Validation;

public sealed class PolicyWritableFieldsValidator : AbstractValidator<IPolicyWritableFields>
{
    public PolicyWritableFieldsValidator()
    {
        RuleFor(x => x.PolicyType)
            .NotEmpty()
            .WithErrorCode("POLICY_TYPE_REQUIRED")
            .WithMessage("Indica el tipo de póliza.")
            .Must(InsurancePolicyTypes.IsValid)
            .WithErrorCode("POLICY_TYPE_INVALID")
            .WithMessage("El tipo de póliza debe ser soat, all_risk, civil_liability, life u other.");
        RuleFor(x => x.PaymentMode)
            .Must(InsurancePaymentModes.IsValid)
            .When(x => !string.IsNullOrWhiteSpace(x.PaymentMode))
            .WithErrorCode("PAYMENT_MODE_INVALID")
            .WithMessage("La forma de pago debe ser single o installments.");
        RuleFor(x => x.PremiumTotal)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("PREMIUM_INVALID")
            .WithMessage("El valor de la prima no puede ser negativo.");
        RuleFor(x => x.Currency)
            .MaximumLength(3)
            .When(x => x.Currency is not null)
            .WithErrorCode("CURRENCY_INVALID")
            .WithMessage("La moneda debe tener 3 letras.");
        RuleFor(x => x.InstallmentsCount)
            .NotNull()
            .GreaterThanOrEqualTo(2)
            .When(x => InsurancePaymentModes.IsValid(x.PaymentMode)
                && InsurancePaymentModes.Normalize(x.PaymentMode!) == InsurancePaymentModes.Installments)
            .WithErrorCode("INSTALLMENTS_INVALID")
            .WithMessage("Indica el número de cuotas (2 o más).");
        RuleFor(x => x.InstallmentAmount)
            .GreaterThan(0)
            .When(x => x.InstallmentAmount is not null)
            .WithErrorCode("INSTALLMENT_AMOUNT_INVALID")
            .WithMessage("El valor de la cuota debe ser mayor que 0.");
        RuleFor(x => x.PolicyNumber).MaximumLength(80)
            .WithErrorCode("POLICY_NUMBER_TOO_LONG")
            .WithMessage("El número de póliza admite hasta 80 caracteres.");
        RuleFor(x => x.CoverageNotes).MaximumLength(1000)
            .WithErrorCode("COVERAGE_NOTES_TOO_LONG")
            .WithMessage("Las notas de cobertura admiten hasta 1000 caracteres.");
        RuleFor(x => x.InsurerProviderName).MaximumLength(200)
            .WithErrorCode("INSURER_NAME_TOO_LONG")
            .WithMessage("El nombre de la aseguradora admite hasta 200 caracteres.");
        RuleFor(x => x.StartsOn)
            .NotEqual(default(DateOnly))
            .WithErrorCode("STARTS_ON_REQUIRED")
            .WithMessage("Indica la fecha de inicio de la póliza.");
        RuleFor(x => x.EndsOn)
            .NotEqual(default(DateOnly))
            .WithErrorCode("ENDS_ON_REQUIRED")
            .WithMessage("Indica la fecha de vencimiento de la póliza.");
    }
}
