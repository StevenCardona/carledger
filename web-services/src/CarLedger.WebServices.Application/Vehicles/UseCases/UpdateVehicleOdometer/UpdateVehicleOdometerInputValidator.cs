using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;

public sealed class UpdateVehicleOdometerInputValidator : AbstractValidator<UpdateVehicleOdometerInput>
{
    public UpdateVehicleOdometerInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.OdometerKm)
            .InclusiveBetween(0, 3_000_000)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be between 0 and 3000000.");
    }
}
