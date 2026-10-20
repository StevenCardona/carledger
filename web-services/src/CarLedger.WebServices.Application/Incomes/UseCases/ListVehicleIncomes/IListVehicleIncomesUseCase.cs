using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;

public interface IListVehicleIncomesUseCase
{
    Task<Result<ListVehicleIncomesOutput>> ExecuteAsync(
        ListVehicleIncomesInput input,
        CancellationToken cancellationToken);
}
