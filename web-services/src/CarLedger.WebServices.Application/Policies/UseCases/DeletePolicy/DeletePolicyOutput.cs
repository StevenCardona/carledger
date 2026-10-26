namespace CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;

public sealed class DeletePolicyOutput
{
    public required Guid PolicyId { get; init; }
}