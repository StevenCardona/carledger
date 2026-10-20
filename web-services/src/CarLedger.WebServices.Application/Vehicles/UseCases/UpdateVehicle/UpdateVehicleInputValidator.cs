using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;

public sealed class UpdateVehicleInputValidator : AbstractValidator<UpdateVehicleInput>
{
    public UpdateVehicleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.MakeId).NotEmpty();
        RuleFor(x => x.ModelId).NotEmpty();
        RuleFor(x => x.VehicleClassId).NotEmpty();
        RuleFor(x => x.ServiceTypeId).NotEmpty();
        RuleFor(x => x.Plate).NotEmpty().MaximumLength(16);
        RuleFor(x => x.CurrentOdometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Current odometer must be greater than or equal to 0.");
        RuleFor(x => x.ModelYear).InclusiveBetween(1900, 2100);
        RuleFor(x => x.Vin).MaximumLength(32);
        RuleFor(x => x.EngineNumber).MaximumLength(64);
        RuleFor(x => x.ChassisNumber).MaximumLength(64);
        RuleFor(x => x.Color).MaximumLength(64);
        RuleFor(x => x.FuelType)
            .NotEmpty()
            .WithErrorCode("FUEL_TYPE_REQUIRED")
            .WithMessage("Fuel type is required.")
            .MaximumLength(40);
    }
}
