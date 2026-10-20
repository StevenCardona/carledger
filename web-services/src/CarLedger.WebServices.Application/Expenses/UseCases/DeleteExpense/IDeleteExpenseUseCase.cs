using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Expenses.UseCases.DeleteExpense;

public interface IDeleteExpenseUseCase
{
    Task<Result<DeleteExpenseOutput>> ExecuteAsync(
        DeleteExpenseInput input,
        CancellationToken cancellationToken);
}
