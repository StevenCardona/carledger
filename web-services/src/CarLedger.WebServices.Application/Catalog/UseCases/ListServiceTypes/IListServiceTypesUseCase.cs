using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListServiceTypes;

public interface IListServiceTypesUseCase
{
    Task<Result<ListServiceTypesOutput>> ExecuteAsync(
        ListServiceTypesInput input,
        CancellationToken cancellationToken);
}
