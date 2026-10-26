using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;

public sealed class AcceptMemberInvitationInputValidator : AbstractValidator<AcceptMemberInvitationInput>
{
    public AcceptMemberInvitationInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.Token).NotEmpty().MinimumLength(16);
    }
}
