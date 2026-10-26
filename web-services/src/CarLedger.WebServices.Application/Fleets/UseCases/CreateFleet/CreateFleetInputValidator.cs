using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;

public sealed class CreateFleetInputValidator : AbstractValidator<CreateFleetInput>
{
    public CreateFleetInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
    }
}
