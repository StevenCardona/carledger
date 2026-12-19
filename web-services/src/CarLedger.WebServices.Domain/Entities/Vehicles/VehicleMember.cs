using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>
/// Access grant on a vehicle (owner/admin/collaborator/viewer). Design B-01.
/// Legal ownership remains in <see cref="VehicleOwnership"/>.
/// </summary>
public sealed class VehicleMember : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    /// <summary>Null while the invitation is pending acceptance.</summary>
    public Guid? UserId { get; set; }

    public User? User { get; set; }

    public string Role { get; set; } = VehicleMemberRoles.Viewer;

    public string Status { get; set; } = VehicleMemberStatuses.Pending;

    public string? InviteTokenHash { get; set; }

    public DateTimeOffset? InviteExpiresAt { get; set; }

    public Guid? InvitedByUserId { get; set; }

    public User? InvitedByUser { get; set; }

    public DateTimeOffset? AcceptedAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }
}
