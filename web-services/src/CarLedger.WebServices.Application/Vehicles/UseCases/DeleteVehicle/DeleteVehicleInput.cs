namespace CarLedger.WebServices.Application.Vehicles.UseCases.DeleteVehicle;

public sealed class DeleteVehicleInput
{
    public required string ClerkUserId { get; set; }

    public required Guid VehicleId { get; set; }

    /// <summary>Why the vehicle is removed: <c>sold</c>, <c>no_longer</c> or <c>mistake</c> (design VD-07).</summary>
    public string? Reason { get; set; }
}
