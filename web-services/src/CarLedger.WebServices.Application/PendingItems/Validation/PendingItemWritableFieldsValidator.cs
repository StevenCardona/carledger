using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.Validation;

public sealed class PendingItemWritableFieldsValidator : AbstractValidator<IPendingItemWritableFields>
{
    public PendingItemWritableFieldsValidator()
    {
        RuleFor(x => x.ConceptCode)
            .NotEmpty()
            .WithErrorCode("CONCEPT_REQUIRED")
            .WithMessage("conceptCode is required.")
            .Must(ExpenseConceptCodes.IsValid)
            .WithErrorCode("CONCEPT_INVALID")
            .WithMessage("conceptCode must be one of: oil_change, maintenance_general, soat, tecnomecanica, vehicle_tax, insurance, other.");

        RuleFor(x => x.Title)
            .MaximumLength(PendingItemDefaults.TitleMaxLength)
            .WithErrorCode("TITLE_TOO_LONG")
            .WithMessage($"title must be at most {PendingItemDefaults.TitleMaxLength} characters.");
        RuleFor(x => x.Title)
            .NotEmpty()
            .When(x => x.ConceptCode is not null
                && string.Equals(x.ConceptCode.Trim(), ExpenseConceptCodes.Other, StringComparison.OrdinalIgnoreCase))
            .WithErrorCode("TITLE_REQUIRED")
            .WithMessage("Escribe cómo se llama.");

        RuleFor(x => x)
            .Must(x => x.DueDate is not null || x.DueOdometerKm is not null)
            .WithName("dueDate")
            .WithErrorCode("DUE_REQUIRED")
            .WithMessage("Indica una fecha o un kilometraje.");
        RuleFor(x => x.DueOdometerKm)
            .GreaterThanOrEqualTo(0)
            .When(x => x.DueOdometerKm is not null)
            .WithErrorCode("DUE_ODOMETER_INVALID")
            .WithMessage("dueOdometerKm must be greater than or equal to 0.");

        RuleFor(x => x.RepeatEveryMonths)
            .InclusiveBetween(1, 120)
            .When(x => x.RepeatEveryMonths is not null)
            .WithErrorCode("REPEAT_MONTHS_INVALID")
            .WithMessage("repeatEveryMonths must be between 1 and 120.");
        RuleFor(x => x.RepeatEveryKm)
            .InclusiveBetween(1, 1_000_000)
            .When(x => x.RepeatEveryKm is not null)
            .WithErrorCode("REPEAT_KM_INVALID")
            .WithMessage("repeatEveryKm must be between 1 and 1000000.");

        RuleFor(x => x.EstimatedAmount)
            .InclusiveBetween(1m, 999_999_999m)
            .When(x => x.EstimatedAmount is not null)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Escribe cuánto fue.");

        RuleFor(x => x.NotifyDaysBefore)
            .InclusiveBetween(0, 365)
            .When(x => x.NotifyDaysBefore is not null)
            .WithErrorCode("NOTIFY_DAYS_INVALID")
            .WithMessage("notifyDaysBefore must be between 0 and 365.");
        RuleFor(x => x.NotifyKmBefore)
            .InclusiveBetween(0, 100_000)
            .When(x => x.NotifyKmBefore is not null)
            .WithErrorCode("NOTIFY_KM_INVALID")
            .WithMessage("notifyKmBefore must be between 0 and 100000.");

        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}
