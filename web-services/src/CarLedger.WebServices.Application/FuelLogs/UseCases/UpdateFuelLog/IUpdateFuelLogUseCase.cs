using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;

public interface IUpdateFuelLogUseCase
{
    Task<Result<UpdateFuelLogOutput>> ExecuteAsync(
        UpdateFuelLogInput input,
        CancellationToken cancellationToken);
}
