namespace CarLedger.WebServices.Application.Vehicles.Access.Models;

public sealed class VehicleMemberItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public Guid? UserId { get; init; }

    public string? DisplayName { get; init; }

    public string? Email { get; init; }

    public required string Role { get; init; }

    public required string Status { get; init; }

    public DateTimeOffset? InviteExpiresAt { get; init; }

    public DateTimeOffset? AcceptedAt { get; init; }
}
