using CarLedger.WebServices.Application.Policies.Models;

namespace CarLedger.WebServices.Application.Policies.UseCases.UpdatePolicy;

public sealed class UpdatePolicyOutput
{
    public required PolicyItem Policy { get; init; }
}