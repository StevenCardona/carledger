using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Application.Vehicles.Access;

/// <summary>
/// Resolves vehicle access via <c>vehicle_members</c> (design B-01).
/// Falls back to active ownership when no membership row exists yet.
/// </summary>
public interface IVehicleAccessService
{
    Task<VehicleAccessResult?> GetAccessAsync(
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<VehicleAccessResult>> ListAccessibleAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<bool> CanAsync(
        Guid vehicleId,
        Guid userId,
        string action,
        CancellationToken cancellationToken);

    /// <summary>
    /// True when the role may invite the given target role
    /// (owner: any; admin: collaborator and viewer only).
    /// </summary>
    static bool CanInviteRole(string actorRole, string targetRole)
    {
        var actor = VehicleMemberRoles.Normalize(actorRole);
        var target = VehicleMemberRoles.Normalize(targetRole);
        if (actor == VehicleMemberRoles.Owner)
        {
            return VehicleMemberRoles.IsValid(target) && target != VehicleMemberRoles.Owner;
        }

        if (actor == VehicleMemberRoles.Admin)
        {
            return target is VehicleMemberRoles.Collaborator or VehicleMemberRoles.Viewer;
        }

        return false;
    }

    static bool Allows(string role, string action)
    {
        var normalizedRole = VehicleMemberRoles.Normalize(role);
        return action switch
        {
            VehicleAccessActions.View => true,
            VehicleAccessActions.RecordMovement
                or VehicleAccessActions.EditOwnMovement
                or VehicleAccessActions.ManagePending =>
                normalizedRole is VehicleMemberRoles.Owner
                    or VehicleMemberRoles.Admin
                    or VehicleMemberRoles.Collaborator,
            VehicleAccessActions.EditAnyMovement
                or VehicleAccessActions.EditAnyPending
                or VehicleAccessActions.EditVehicle =>
                normalizedRole is VehicleMemberRoles.Owner or VehicleMemberRoles.Admin,
            VehicleAccessActions.Invite =>
                normalizedRole is VehicleMemberRoles.Owner or VehicleMemberRoles.Admin,
            VehicleAccessActions.RemoveVehicle =>
                normalizedRole == VehicleMemberRoles.Owner,
            _ => false
        };
    }
}
