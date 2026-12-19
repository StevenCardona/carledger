using CarLedger.WebServices.Application.Policies.Models;

namespace CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;

public sealed class ListVehiclePoliciesOutput
{
    public required IReadOnlyList<PolicyItem> Items { get; init; }
}