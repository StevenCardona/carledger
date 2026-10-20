using CarLedger.WebServices.Application.Vehicles.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicle;

public sealed class GetVehicleOutput
{
    public required VehicleDetailItem Vehicle { get; init; }
}
