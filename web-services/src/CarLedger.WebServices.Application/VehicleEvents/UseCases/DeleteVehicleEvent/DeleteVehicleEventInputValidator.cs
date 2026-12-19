using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.DeleteVehicleEvent;

public sealed class DeleteVehicleEventInputValidator : AbstractValidator<DeleteVehicleEventInput>
{
    public DeleteVehicleEventInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.EventId).NotEmpty();
    }
}