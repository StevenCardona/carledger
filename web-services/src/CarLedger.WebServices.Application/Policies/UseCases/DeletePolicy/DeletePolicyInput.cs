namespace CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;

public sealed class DeletePolicyInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid PolicyId { get; set; }
}