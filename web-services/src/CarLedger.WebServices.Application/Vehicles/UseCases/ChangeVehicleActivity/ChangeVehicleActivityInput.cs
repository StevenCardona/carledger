namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public sealed class ChangeVehicleActivityInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public required string ActivityType { get; set; }

    public string? PlatformOrClient { get; set; }

    public required DateOnly StartedOn { get; set; }
}
