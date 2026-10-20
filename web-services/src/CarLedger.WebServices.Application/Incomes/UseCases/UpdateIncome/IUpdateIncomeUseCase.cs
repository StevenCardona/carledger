using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;

public interface IUpdateIncomeUseCase
{
    Task<Result<UpdateIncomeOutput>> ExecuteAsync(
        UpdateIncomeInput input,
        CancellationToken cancellationToken);
}
