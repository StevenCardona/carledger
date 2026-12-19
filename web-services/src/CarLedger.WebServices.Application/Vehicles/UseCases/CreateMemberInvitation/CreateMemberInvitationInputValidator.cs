using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;

public sealed class CreateMemberInvitationInputValidator : AbstractValidator<CreateMemberInvitationInput>
{
    public CreateMemberInvitationInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(VehicleMemberRoles.IsValid)
            .WithErrorCode("ROLE_INVALID")
            .WithMessage("role is not valid.")
            .Must(role => VehicleMemberRoles.Normalize(role) != VehicleMemberRoles.Owner)
            .WithErrorCode("ROLE_OWNER_FORBIDDEN")
            .WithMessage("Cannot invite as owner.");
    }
}
