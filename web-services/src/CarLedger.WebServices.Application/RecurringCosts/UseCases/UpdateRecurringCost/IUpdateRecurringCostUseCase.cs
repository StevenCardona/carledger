using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;

public interface IUpdateRecurringCostUseCase
{
    Task<Result<UpdateRecurringCostOutput>> ExecuteAsync(
        UpdateRecurringCostInput input,
        CancellationToken cancellationToken);
}
