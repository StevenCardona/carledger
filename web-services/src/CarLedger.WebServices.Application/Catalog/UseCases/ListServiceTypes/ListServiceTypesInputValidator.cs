using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;

public sealed class ListServiceTypesInputValidator : AbstractValidator<ListServiceTypesInput>
{
    public ListServiceTypesInputValidator()
    {
    }
}
