using CarLedger.WebServices.Application.Vehicles.Access.Models;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;

public sealed class ListVehicleMembersOutput
{
    public required IReadOnlyList<VehicleMemberItem> Items { get; init; }
}
