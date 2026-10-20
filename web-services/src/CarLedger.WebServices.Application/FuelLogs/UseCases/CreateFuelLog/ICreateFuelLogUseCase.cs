using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public interface ICreateFuelLogUseCase
{
    Task<Result<CreateFuelLogOutput>> ExecuteAsync(
        CreateFuelLogInput input,
        CancellationToken cancellationToken);
}
