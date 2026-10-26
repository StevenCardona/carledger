using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.ListVehicleEvents;

public sealed class ListVehicleEventsInputValidator : AbstractValidator<ListVehicleEventsInput>
{
    public ListVehicleEventsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}