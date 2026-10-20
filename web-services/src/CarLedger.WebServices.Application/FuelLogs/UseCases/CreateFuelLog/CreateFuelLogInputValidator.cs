using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogInputValidator : AbstractValidator<CreateFuelLogInput>
{
    public CreateFuelLogInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Odometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be greater than or equal to 0.");
        RuleFor(x => x.Gallons)
            .GreaterThan(0)
            .WithErrorCode("GALLONS_INVALID")
            .WithMessage("Gallons must be greater than 0.");
        RuleFor(x => x.PricePerGallon)
            .GreaterThan(0)
            .WithErrorCode("PRICE_PER_GALLON_INVALID")
            .WithMessage("Price per gallon must be greater than 0.");
        RuleFor(x => x.FuelType)
            .Must(FuelTypes.IsValid)
            .WithErrorCode("FUEL_TYPE_INVALID")
            .WithMessage("fuelType must be corriente, extra, diesel, or gas.");
    }
}
