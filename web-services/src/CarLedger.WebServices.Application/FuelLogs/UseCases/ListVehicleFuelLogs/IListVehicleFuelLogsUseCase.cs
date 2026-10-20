using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;

public interface IListVehicleFuelLogsUseCase
{
    Task<Result<ListVehicleFuelLogsOutput>> ExecuteAsync(
        ListVehicleFuelLogsInput input,
        CancellationToken cancellationToken);
}
