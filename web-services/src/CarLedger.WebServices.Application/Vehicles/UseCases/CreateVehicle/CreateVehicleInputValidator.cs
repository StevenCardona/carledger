using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public sealed class CreateVehicleInputValidator : AbstractValidator<CreateVehicleInput>
{
    public CreateVehicleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x)
            .Must(x => (x.MakeId is { } makeId && makeId != Guid.Empty && x.ModelId is { } modelId && modelId != Guid.Empty)
                || (!string.IsNullOrWhiteSpace(x.CustomMake) && !string.IsNullOrWhiteSpace(x.CustomModel)))
            .WithName("makeId")
            .WithErrorCode("MAKE_MODEL_REQUIRED")
            .WithMessage("Select a make and model from the catalog or enter customMake and customModel.");
        RuleFor(x => x)
            .Must(x => !(x.MakeId is not null && !string.IsNullOrWhiteSpace(x.CustomMake)))
            .WithName("customMake")
            .WithErrorCode("MAKE_MODEL_AMBIGUOUS")
            .WithMessage("Use either the catalog make/model or the custom make/model, not both.");
        RuleFor(x => x.CustomMake).MaximumLength(60);
        RuleFor(x => x.CustomModel).MaximumLength(60);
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
        RuleFor(x => x.FuelType).MaximumLength(40);
        RuleFor(x => x.EngineCc)
            .InclusiveBetween(1, 20000)
            .When(x => x.EngineCc is not null)
            .WithErrorCode("ENGINE_CC_INVALID")
            .WithMessage("engineCc must be between 1 and 20000.");
        RuleFor(x => x.Transmission)
            .Must(VehicleTransmissionTypes.IsValid)
            .When(x => !string.IsNullOrWhiteSpace(x.Transmission))
            .WithErrorCode("TRANSMISSION_INVALID")
            .WithMessage("transmission must be manual or automatic.");
        RuleFor(x => x.PreviousOwnersCount)
            .InclusiveBetween(0, 50)
            .When(x => x.PreviousOwnersCount is not null)
            .WithErrorCode("PREVIOUS_OWNERS_INVALID")
            .WithMessage("previousOwnersCount must be between 0 and 50.");
        RuleFor(x => x.Activity).NotNull()
            .WithErrorCode("ACTIVITY_REQUIRED")
            .WithMessage("Initial activity is required.");
        RuleFor(x => x.Activity.ActivityType)
            .Must(VehicleActivityTypes.IsValid)
            .When(x => x.Activity is not null)
            .WithErrorCode("ACTIVITY_TYPE_INVALID")
            .WithMessage("Activity type is invalid.");
        RuleFor(x => x.Activity.PlatformOrClient)
            .MaximumLength(160)
            .When(x => x.Activity is not null);
        RuleFor(x => x.Activity.StartedOn)
            .NotEmpty()
            .When(x => x.Activity is not null);
    }
}
