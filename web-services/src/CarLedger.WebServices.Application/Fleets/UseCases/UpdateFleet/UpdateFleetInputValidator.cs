using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;

public sealed class UpdateFleetInputValidator : AbstractValidator<UpdateFleetInput>
{
    public UpdateFleetInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.FleetId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
    }
}
