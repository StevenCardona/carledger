using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.SetFleetVehicles;

public sealed class SetFleetVehiclesInputValidator : AbstractValidator<SetFleetVehiclesInput>
{
    public SetFleetVehiclesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.FleetId).NotEmpty();
        RuleFor(x => x.VehicleIds).NotNull();
    }
}
