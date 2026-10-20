using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public sealed class CreateVehicleOutput
{
    public required VehicleDetailItem Vehicle { get; init; }
}
