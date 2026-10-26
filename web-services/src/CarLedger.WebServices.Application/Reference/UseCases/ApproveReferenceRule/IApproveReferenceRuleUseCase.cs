using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;

public interface IApproveReferenceRuleUseCase
{
    Task<Result<ApproveReferenceRuleOutput>> ExecuteAsync(
        ApproveReferenceRuleInput input,
        CancellationToken cancellationToken);
}
