using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;

public interface ICreateReferenceRuleUseCase
{
    Task<Result<CreateReferenceRuleOutput>> ExecuteAsync(
        CreateReferenceRuleInput input,
        CancellationToken cancellationToken);
}
