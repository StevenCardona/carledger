using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.RevokeVehicleMember;

public sealed class RevokeVehicleMemberInputValidator : AbstractValidator<RevokeVehicleMemberInput>
{
    public RevokeVehicleMemberInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
    }
}
