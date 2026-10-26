namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.ListMaintenanceSuggestions;

public sealed class ListMaintenanceSuggestionsInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }
}
