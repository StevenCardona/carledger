namespace CarLedger.WebServices.Application.Fleets.UseCases.DeleteFleet;

public sealed class DeleteFleetInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid FleetId { get; set; }
}
