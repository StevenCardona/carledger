using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;

public interface IListTrimsUseCase
{
    Task<Result<ListTrimsOutput>> ExecuteAsync(
        ListTrimsInput input,
        CancellationToken cancellationToken);
}
