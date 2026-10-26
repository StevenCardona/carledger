using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Providers.UseCases.CreateProvider;

public interface ICreateProviderUseCase
{
    Task<Result<CreateProviderOutput>> ExecuteAsync(
        CreateProviderInput input,
        CancellationToken cancellationToken);
}
