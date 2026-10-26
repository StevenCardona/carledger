using FluentValidation;

namespace CarLedger.WebServices.Application.Fleets.UseCases.ListFleets;

public sealed class ListFleetsInputValidator : AbstractValidator<ListFleetsInput>
{
    public ListFleetsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
    }
}
