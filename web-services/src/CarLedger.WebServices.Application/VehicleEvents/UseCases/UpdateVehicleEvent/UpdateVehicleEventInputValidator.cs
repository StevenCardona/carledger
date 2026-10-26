using CarLedger.WebServices.Application.VehicleEvents.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.UpdateVehicleEvent;

public sealed class UpdateVehicleEventInputValidator : AbstractValidator<UpdateVehicleEventInput>
{
    public UpdateVehicleEventInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.EventId).NotEmpty();
        Include(new VehicleEventWritableFieldsValidator());
    }
}