using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Incomes.UseCases.DeleteIncome;

public interface IDeleteIncomeUseCase
{
    Task<Result<DeleteIncomeOutput>> ExecuteAsync(
        DeleteIncomeInput input,
        CancellationToken cancellationToken);
}
