using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public interface ICreateIncomeUseCase
{
    Task<Result<CreateIncomeOutput>> ExecuteAsync(
        CreateIncomeInput input,
        CancellationToken cancellationToken);
}
