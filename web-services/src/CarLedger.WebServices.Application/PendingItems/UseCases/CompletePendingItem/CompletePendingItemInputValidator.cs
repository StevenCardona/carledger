using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;

public sealed class CompletePendingItemInputValidator : AbstractValidator<CompletePendingItemInput>
{
    public CompletePendingItemInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PendingItemId).NotEmpty();
        RuleFor(x => x.Date)
            .NotEqual(default(DateOnly))
            .WithErrorCode("DATE_REQUIRED")
            .WithMessage("date is required.");
        RuleFor(x => x.Amount)
            .InclusiveBetween(1m, 999_999_999m)
            .When(x => x.Amount is not null)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Escribe cuánto fue.");
        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0)
            .When(x => x.OdometerKm is not null)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be greater than or equal to 0.");
        RuleFor(x => x.ProviderName).MaximumLength(200);
    }
}
