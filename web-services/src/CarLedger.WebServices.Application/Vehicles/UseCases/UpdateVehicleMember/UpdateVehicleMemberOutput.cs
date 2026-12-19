using CarLedger.WebServices.Application.Vehicles.Access.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleMember;

public sealed class UpdateVehicleMemberOutput
{
    public required VehicleMemberItem Member { get; init; }
}
