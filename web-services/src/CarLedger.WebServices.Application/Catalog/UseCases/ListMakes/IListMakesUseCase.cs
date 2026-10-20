using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListMakes;

public interface IListMakesUseCase
{
    Task<Result<ListMakesOutput>> ExecuteAsync(
        ListMakesInput input,
        CancellationToken cancellationToken);
}
