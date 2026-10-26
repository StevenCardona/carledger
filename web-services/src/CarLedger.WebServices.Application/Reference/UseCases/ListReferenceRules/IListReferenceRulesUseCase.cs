using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;

public interface IListReferenceRulesUseCase
{
    Task<Result<ListReferenceRulesOutput>> ExecuteAsync(
        ListReferenceRulesInput input,
        CancellationToken cancellationToken);
}
