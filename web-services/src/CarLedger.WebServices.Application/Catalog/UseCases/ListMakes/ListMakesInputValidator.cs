using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;

public sealed class ListMakesInputValidator : AbstractValidator<ListMakesInput>
{
    public ListMakesInputValidator()
    {
    }
}
