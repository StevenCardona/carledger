using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListCities;

public sealed class ListCitiesInputValidator : AbstractValidator<ListCitiesInput>
{
    public ListCitiesInputValidator()
    {
        RuleFor(x => x.Q)
            .MaximumLength(120)
            .When(x => x.Q is not null);
    }
}
