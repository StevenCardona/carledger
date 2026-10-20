using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;

public sealed class GetVehicleInputValidator : AbstractValidator<GetVehicleInput>
{
    public GetVehicleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
