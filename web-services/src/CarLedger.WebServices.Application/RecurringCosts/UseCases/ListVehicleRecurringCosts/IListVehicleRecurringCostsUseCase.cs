using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.ListVehicleRecurringCosts;

public interface IListVehicleRecurringCostsUseCase
{
    Task<Result<ListVehicleRecurringCostsOutput>> ExecuteAsync(
        ListVehicleRecurringCostsInput input,
        CancellationToken cancellationToken);
}
