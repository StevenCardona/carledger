namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.DeleteVehicleEvent;

public sealed class DeleteVehicleEventInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public Guid EventId { get; set; }
}