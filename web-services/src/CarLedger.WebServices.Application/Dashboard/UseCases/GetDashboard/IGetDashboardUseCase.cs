using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;

public interface IGetDashboardUseCase
{
    Task<Result<GetDashboardOutput>> ExecuteAsync(
        GetDashboardInput input,
        CancellationToken cancellationToken);
}
