using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;

public interface IListVehicleActivitiesUseCase
{
    Task<Result<ListVehicleActivitiesOutput>> ExecuteAsync(
        ListVehicleActivitiesInput input,
        CancellationToken cancellationToken);
}
