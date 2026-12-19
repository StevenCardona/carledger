using CarLedger.WebServices.Application.VehicleEvents.Validation;

namespace CarLedger.WebServices.Application.VehicleEvents.UseCases.CreateVehicleEvent;

public sealed class CreateVehicleEventInput : IVehicleEventWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public required string Type { get; set; }

    public DateOnly EventDate { get; set; }

    public required string Title { get; set; }

    public string? Description { get; set; }

    public int? OdometerKm { get; set; }

    public Guid? ExpenseId { get; set; }
}