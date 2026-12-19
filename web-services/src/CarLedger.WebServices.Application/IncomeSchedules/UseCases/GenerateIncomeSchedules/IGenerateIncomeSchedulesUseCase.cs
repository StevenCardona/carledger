using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.GenerateIncomeSchedules;

/// <summary>Generates the incomes due from every active income schedule (design B-07).</summary>
public interface IGenerateIncomeSchedulesUseCase
{
    Task<Result<GenerateIncomeSchedulesOutput>> ExecuteAsync(
        GenerateIncomeSchedulesInput input,
        CancellationToken cancellationToken);
}