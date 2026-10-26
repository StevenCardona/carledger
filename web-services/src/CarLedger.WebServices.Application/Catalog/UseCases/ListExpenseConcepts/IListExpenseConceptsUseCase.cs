using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListExpenseConcepts;

public interface IListExpenseConceptsUseCase
{
    Task<Result<ListExpenseConceptsOutput>> ExecuteAsync(
        ListExpenseConceptsInput input,
        CancellationToken cancellationToken);
}
