using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;

public interface ICreateExpenseUseCase
{
    Task<Result<CreateExpenseOutput>> ExecuteAsync(
        CreateExpenseInput input,
        CancellationToken cancellationToken);
}
