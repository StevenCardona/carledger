namespace CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;

public sealed class ApproveReferenceRuleInput
{
    public Guid RuleId { get; set; }

    /// <summary>Audit label for <c>approved_by</c> (e.g. reference-api-key).</summary>
    public string ApprovedBy { get; set; } = "reference-api-key";
}
