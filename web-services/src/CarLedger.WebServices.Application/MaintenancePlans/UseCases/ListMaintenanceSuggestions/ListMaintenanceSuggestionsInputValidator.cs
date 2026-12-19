using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;

public sealed class ListMaintenanceSuggestionsInputValidator : AbstractValidator<ListMaintenanceSuggestionsInput>
{
    public ListMaintenanceSuggestionsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
