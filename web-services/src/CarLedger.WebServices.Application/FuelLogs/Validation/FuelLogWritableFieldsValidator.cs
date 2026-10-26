using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.Validation;

public sealed class FuelLogWritableFieldsValidator : AbstractValidator<IFuelLogWritableFields>
{
    public FuelLogWritableFieldsValidator()
    {
        RuleFor(x => x.Odometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be greater than or equal to 0.");
        RuleFor(x => x.Gallons)
            .InclusiveBetween(FuelLogCalculator.MinGallons, FuelLogCalculator.MaxGallons)
            .WithErrorCode("GALLONS_INVALID")
            .WithMessage("Revisa los galones.");
        RuleFor(x => x.Amount)
            .InclusiveBetween(1m, FuelLogCalculator.MaxAmount)
            .When(x => x.Amount is not null)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Escribe cuánto fue.");
        RuleFor(x => x.PricePerGallon)
            .GreaterThan(0)
            .When(x => x.PricePerGallon is not null)
            .WithErrorCode("PRICE_PER_GALLON_INVALID")
            .WithMessage("Revisa el precio por galón.");
        RuleFor(x => x)
            .Must(x => x.Amount is > 0 || x.PricePerGallon is > 0)
            .WithName("amount")
            .WithErrorCode("AMOUNT_REQUIRED")
            .WithMessage("Escribe cuánto fue.");
        RuleFor(x => x.FuelType)
            .Must(value => string.IsNullOrWhiteSpace(value) || FuelTypes.IsValid(value))
            .WithErrorCode("FUEL_TYPE_INVALID")
            .WithMessage("Tipo de combustible no válido.");
    }
}
