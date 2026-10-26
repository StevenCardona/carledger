using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;

public interface IListMaintenanceSuggestionsUseCase
{
    Task<Result<ListMaintenanceSuggestionsOutput>> ExecuteAsync(
        ListMaintenanceSuggestionsInput input,
        CancellationToken cancellationToken);
}
