using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListCities;

public interface IListCitiesUseCase
{
    Task<Result<ListCitiesOutput>> ExecuteAsync(
        ListCitiesInput input,
        CancellationToken cancellationToken);
}
