using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;

public interface IListVehicleClassesUseCase
{
    Task<Result<ListVehicleClassesOutput>> ExecuteAsync(
        ListVehicleClassesInput input,
        CancellationToken cancellationToken);
}
