using CarLedger.WebServices.Application.VehicleEvents.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;

public sealed class CreateVehicleEventInputValidator : AbstractValidator<CreateVehicleEventInput>
{
    public CreateVehicleEventInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new VehicleEventWritableFieldsValidator());
    }
}