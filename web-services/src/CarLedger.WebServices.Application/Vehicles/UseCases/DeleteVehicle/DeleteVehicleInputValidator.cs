using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public sealed class DeleteVehicleInputValidator : AbstractValidator<DeleteVehicleInput>
{
    public DeleteVehicleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
