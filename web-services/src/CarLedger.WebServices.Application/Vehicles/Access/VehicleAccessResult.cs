namespace CarLedger.WebServices.Application.Vehicles.Access;

/// <summary>Resolved membership for the current user on a vehicle.</summary>
public sealed class VehicleAccessResult
{
    public required Guid VehicleId { get; init; }

    public required Guid UserId { get; init; }

    public required string Role { get; init; }

    public Guid? MemberId { get; init; }
}
