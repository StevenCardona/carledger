using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.Validation;

public sealed class IncomeScheduleWritableFieldsValidator : AbstractValidator<IIncomeScheduleWritableFields>
{
    public IncomeScheduleWritableFieldsValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("El valor del ingreso debe ser mayor que 0.");
        RuleFor(x => x.Currency)
            .MaximumLength(3)
            .When(x => x.Currency is not null)
            .WithErrorCode("CURRENCY_INVALID")
            .WithMessage("La moneda debe tener 3 letras.");
        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithErrorCode("DESCRIPTION_TOO_LONG")
            .WithMessage("La descripción admite hasta 500 caracteres.");
        RuleFor(x => x.Frequency)
            .NotEmpty()
            .WithErrorCode("FREQUENCY_REQUIRED")
            .WithMessage("Indica la frecuencia del ingreso.")
            .Must(IncomeScheduleFrequencies.IsValid)
            .WithErrorCode("FREQUENCY_INVALID")
            .WithMessage("La frecuencia debe ser daily, weekly o monthly.");
        RuleFor(x => x.StartsOn)
            .NotEqual(default(DateOnly))
            .WithErrorCode("STARTS_ON_REQUIRED")
            .WithMessage("Indica desde qué fecha comienza el ingreso recurrente.");
    }
}