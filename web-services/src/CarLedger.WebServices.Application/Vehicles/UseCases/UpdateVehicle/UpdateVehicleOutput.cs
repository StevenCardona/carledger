using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;

public sealed class UpdateVehicleOutput
{
    public required VehicleDetailItem Vehicle { get; init; }
}
