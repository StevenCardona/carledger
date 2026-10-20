using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;

public interface IUpdateExpenseUseCase
{
    Task<Result<UpdateExpenseOutput>> ExecuteAsync(
        UpdateExpenseInput input,
        CancellationToken cancellationToken);
}
