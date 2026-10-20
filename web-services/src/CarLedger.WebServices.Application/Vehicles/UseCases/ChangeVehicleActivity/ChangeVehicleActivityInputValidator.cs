using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public sealed class ChangeVehicleActivityInputValidator : AbstractValidator<ChangeVehicleActivityInput>
{
    public ChangeVehicleActivityInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.ActivityType)
            .Must(VehicleActivityTypes.IsValid)
            .WithErrorCode("ACTIVITY_TYPE_INVALID")
            .WithMessage("Activity type is invalid.");
        RuleFor(x => x.PlatformOrClient).MaximumLength(160);
        RuleFor(x => x.StartedOn).NotEmpty();
    }
}
