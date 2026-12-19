using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseConcepts;

public sealed class ListExpenseConceptsInputValidator : AbstractValidator<ListExpenseConceptsInput>
{
    public ListExpenseConceptsInputValidator()
    {
    }
}
