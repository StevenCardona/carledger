using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public interface IGetVehicleSummaryUseCase
{
    Task<Result<GetVehicleSummaryOutput>> ExecuteAsync(
        GetVehicleSummaryInput input,
        CancellationToken cancellationToken);
}
