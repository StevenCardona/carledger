using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public sealed class DeleteVehicleInputValidator : AbstractValidator<DeleteVehicleInput>
{
    public DeleteVehicleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithErrorCode("REASON_REQUIRED")
            .WithMessage("reason is required: sold, no_longer, or mistake.")
            .Must(VehicleRemovalReasons.IsValid)
            .WithErrorCode("REASON_INVALID")
            .WithMessage("reason must be sold, no_longer, or mistake.");
    }
}
