using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Application.Vehicles.Access;

/// <summary>Failure produced by <see cref="VehicleAccessGuard"/> (404 when hidden, 403 when read-only).</summary>
internal sealed record AccessDenial(ResultStatus Status, Message Message);

/// <summary>
/// Shared permission check for vehicle-scoped resources: members without access to the vehicle get
/// 404 (the vehicle is hidden), members who can see it but lack the action get 403.
/// </summary>
internal static class VehicleAccessGuard
{
    public static async Task<AccessDenial?> DenyAsync(
        IVehicleAccessService vehicleAccessService,
        Guid vehicleId,
        Guid userId,
        string action,
        CancellationToken cancellationToken)
    {
        var canView = await vehicleAccessService.CanAsync(
            vehicleId,
            userId,
            VehicleAccessActions.View,
            cancellationToken);
        if (!canView)
        {
            return new AccessDenial(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        if (action == VehicleAccessActions.View)
        {
            return null;
        }

        var allowed = await vehicleAccessService.CanAsync(vehicleId, userId, action, cancellationToken);
        return allowed
            ? null
            : new AccessDenial(
                ResultStatus.Forbidden,
                new Message(
                    "VEHICLE_FORBIDDEN",
                    "No tienes permiso para hacer esto en este vehículo."));
    }
}
