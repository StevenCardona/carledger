using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.DeleteFleet;

public sealed class DeleteFleetInputValidator : AbstractValidator<DeleteFleetInput>
{
    public DeleteFleetInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.FleetId).NotEmpty();
    }
}
