namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.AcceptMaintenanceSuggestion;

public sealed class AcceptMaintenanceSuggestionInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    /// <summary>Set by the API from the route.</summary>
    public Guid PlanItemId { get; set; }

    /// <summary>Odometer of the last time it was done; empty = use the current odometer.</summary>
    public int? LastOdometerKm { get; set; }
}
