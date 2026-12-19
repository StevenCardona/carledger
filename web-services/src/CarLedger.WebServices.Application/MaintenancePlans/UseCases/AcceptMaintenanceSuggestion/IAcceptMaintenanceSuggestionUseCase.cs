using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;

public interface IAcceptMaintenanceSuggestionUseCase
{
    Task<Result<AcceptMaintenanceSuggestionOutput>> ExecuteAsync(
        AcceptMaintenanceSuggestionInput input,
        CancellationToken cancellationToken);
}
