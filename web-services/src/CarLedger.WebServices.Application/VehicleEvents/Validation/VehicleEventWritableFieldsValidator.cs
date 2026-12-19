using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.VehicleEvents.Validation;

public sealed class VehicleEventWritableFieldsValidator : AbstractValidator<IVehicleEventWritableFields>
{
    public VehicleEventWritableFieldsValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty()
            .WithErrorCode("EVENT_TYPE_REQUIRED")
            .WithMessage("Indica el tipo de evento.")
            .Must(VehicleEventTypes.IsValid)
            .WithErrorCode("EVENT_TYPE_INVALID")
            .WithMessage("El tipo debe ser accident, inspection, modification, major_repair, ownership_change u other.");
        RuleFor(x => x.EventDate)
            .NotEqual(default(DateOnly))
            .WithErrorCode("EVENT_DATE_REQUIRED")
            .WithMessage("Indica la fecha del evento.");
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithErrorCode("EVENT_TITLE_REQUIRED")
            .WithMessage("Escribe un título para el evento.")
            .MaximumLength(200)
            .WithErrorCode("EVENT_TITLE_TOO_LONG")
            .WithMessage("El título admite hasta 200 caracteres.");
        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithErrorCode("EVENT_DESCRIPTION_TOO_LONG")
            .WithMessage("La descripción admite hasta 2000 caracteres.");
        RuleFor(x => x.OdometerKm)
            .GreaterThanOrEqualTo(0)
            .When(x => x.OdometerKm is not null)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("El kilometraje no puede ser negativo.");
    }
}