using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;

public sealed class ListExpenseCategoriesInputValidator : AbstractValidator<ListExpenseCategoriesInput>
{
    public ListExpenseCategoriesInputValidator()
    {
    }
}
