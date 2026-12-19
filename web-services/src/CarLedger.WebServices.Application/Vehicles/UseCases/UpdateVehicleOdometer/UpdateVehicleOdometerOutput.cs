namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleOdometer;

public sealed class UpdateVehicleOdometerOutput
{
    public required Guid VehicleId { get; init; }

    public required int OdometerKm { get; init; }

    public required int PreviousOdometerKm { get; init; }

    public required DateOnly Date { get; init; }
}
