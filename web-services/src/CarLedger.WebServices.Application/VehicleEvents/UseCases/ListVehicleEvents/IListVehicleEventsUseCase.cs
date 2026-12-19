using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.ListVehicleEvents;

public interface IListVehicleEventsUseCase
{
    Task<Result<ListVehicleEventsOutput>> ExecuteAsync(
        ListVehicleEventsInput input,
        CancellationToken cancellationToken);
}