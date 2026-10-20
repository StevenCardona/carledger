using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListModels;

public interface IListModelsUseCase
{
    Task<Result<ListModelsOutput>> ExecuteAsync(
        ListModelsInput input,
        CancellationToken cancellationToken);
}
