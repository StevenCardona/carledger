using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseCategories;

public interface IListExpenseCategoriesUseCase
{
    Task<Result<ListExpenseCategoriesOutput>> ExecuteAsync(
        ListExpenseCategoriesInput input,
        CancellationToken cancellationToken);
}
