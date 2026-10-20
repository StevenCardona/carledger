namespace CarLedger.WebServices.Application.Vehicles.UseCases.ChangeVehicleActivity;

public sealed class ChangeVehicleActivityInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }

    public required string ActivityType { get; set; }

    public string? PlatformOrClient { get; set; }

    public required DateOnly StartedOn { get; set; }
}
