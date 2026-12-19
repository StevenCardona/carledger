namespace CarLedger.WebServices.Application.Fleets.UseCases.CreateFleet;

public sealed class CreateFleetInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public required string Name { get; set; }

    public IReadOnlyList<Guid>? VehicleIds { get; set; }
}
