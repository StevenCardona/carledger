using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;

public sealed class AcceptMaintenanceSuggestionInputValidator : AbstractValidator<AcceptMaintenanceSuggestionInput>
{
    public AcceptMaintenanceSuggestionInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.PlanItemId).NotEmpty();
        RuleFor(x => x.LastOdometerKm)
            .InclusiveBetween(0, 10_000_000)
            .When(x => x.LastOdometerKm is not null)
            .WithErrorCode("LAST_ODOMETER_INVALID")
            .WithMessage("lastOdometerKm must be greater than or equal to 0.");
    }
}
