namespace CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;

public sealed class ApproveReferenceRuleOutput
{
    public required Guid Id { get; init; }

    public required string Type { get; init; }

    public required DateTimeOffset ApprovedAt { get; init; }
}
