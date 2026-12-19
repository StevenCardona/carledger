namespace CarLedger.WebServices.Application.Fleets.UseCases.UpdateFleet;

public sealed class UpdateFleetInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid FleetId { get; set; }

    public required string Name { get; set; }
}
