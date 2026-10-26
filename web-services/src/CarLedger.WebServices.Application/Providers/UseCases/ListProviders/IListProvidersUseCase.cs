using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Providers.UseCases.ListProviders;

public interface IListProvidersUseCase
{
    Task<Result<ListProvidersOutput>> ExecuteAsync(
        ListProvidersInput input,
        CancellationToken cancellationToken);
}
