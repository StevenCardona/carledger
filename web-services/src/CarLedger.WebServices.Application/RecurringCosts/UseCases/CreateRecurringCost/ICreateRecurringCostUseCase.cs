using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.CreateRecurringCost;

public interface ICreateRecurringCostUseCase
{
    Task<Result<CreateRecurringCostOutput>> ExecuteAsync(
        CreateRecurringCostInput input,
        CancellationToken cancellationToken);
}
