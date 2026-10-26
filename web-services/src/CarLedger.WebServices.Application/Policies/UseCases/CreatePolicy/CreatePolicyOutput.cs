using CarLedger.WebServices.Application.Policies.Models;

namespace CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;

public sealed class CreatePolicyOutput
{
    public required PolicyItem Policy { get; init; }

    /// <summary>Pending item generated to remind the renewal (<c>endsOn</c>, every 12 months).</summary>
    public required Guid PendingItemId { get; init; }
}