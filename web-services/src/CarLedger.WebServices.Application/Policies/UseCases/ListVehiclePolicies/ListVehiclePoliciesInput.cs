namespace CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;

public sealed class ListVehiclePoliciesInput
{
    /// <summary>Set by the API from the JWT.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }
}