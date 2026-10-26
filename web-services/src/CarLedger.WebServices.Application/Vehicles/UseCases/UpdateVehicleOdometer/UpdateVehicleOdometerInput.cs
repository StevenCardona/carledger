namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;

public sealed class UpdateVehicleOdometerInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public int OdometerKm { get; set; }

    /// <summary>Date of the reading; defaults to today (Colombia).</summary>
    public DateOnly? Date { get; set; }
}
