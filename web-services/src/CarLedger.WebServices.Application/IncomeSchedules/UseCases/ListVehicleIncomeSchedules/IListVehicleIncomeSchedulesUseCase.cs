using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;

public interface IListVehicleIncomeSchedulesUseCase
{
    Task<Result<ListVehicleIncomeSchedulesOutput>> ExecuteAsync(
        ListVehicleIncomeSchedulesInput input,
        CancellationToken cancellationToken);
}