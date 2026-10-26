using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleAnnualCost;

public sealed class GetVehicleAnnualCostInputValidator : AbstractValidator<GetVehicleAnnualCostInput>
{
    public GetVehicleAnnualCostInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
