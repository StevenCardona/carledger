using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles.Access;

public sealed class VehicleAccessService(
    IReadOnlyRepository<VehicleMember> memberReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository) : IVehicleAccessService
{
    public async Task<VehicleAccessResult?> GetAccessAsync(
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var members = await memberReadRepository.ListAsync(
            member =>
                member.VehicleId == vehicleId
                && member.UserId == userId
                && member.Status == VehicleMemberStatuses.Active,
            cancellationToken);
        var member = members.FirstOrDefault();
        if (member is not null)
        {
            return new VehicleAccessResult
            {
                VehicleId = vehicleId,
                UserId = userId,
                Role = member.Role,
                MemberId = member.Id
            };
        }

        // Compatibility until every ownership is backfilled into vehicle_members.
        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            vehicleId,
            userId,
            cancellationToken);
        if (ownership is null)
        {
            return null;
        }

        return new VehicleAccessResult
        {
            VehicleId = vehicleId,
            UserId = userId,
            Role = VehicleMemberRoles.Owner,
            MemberId = null
        };
    }

    public async Task<IReadOnlyList<VehicleAccessResult>> ListAccessibleAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var byVehicle = new Dictionary<Guid, VehicleAccessResult>();

        var members = await memberReadRepository.ListAsync(
            member =>
                member.UserId == userId
                && member.Status == VehicleMemberStatuses.Active,
            cancellationToken);
        foreach (var member in members)
        {
            byVehicle[member.VehicleId] = new VehicleAccessResult
            {
                VehicleId = member.VehicleId,
                UserId = userId,
                Role = member.Role,
                MemberId = member.Id
            };
        }

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            userId,
            cancellationToken);
        foreach (var ownership in ownerships)
        {
            if (byVehicle.ContainsKey(ownership.VehicleId))
            {
                continue;
            }

            byVehicle[ownership.VehicleId] = new VehicleAccessResult
            {
                VehicleId = ownership.VehicleId,
                UserId = userId,
                Role = VehicleMemberRoles.Owner,
                MemberId = null
            };
        }

        return byVehicle.Values.ToArray();
    }

    public async Task<bool> CanAsync(
        Guid vehicleId,
        Guid userId,
        string action,
        CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(vehicleId, userId, cancellationToken);
        return access is not null && IVehicleAccessService.Allows(access.Role, action);
    }
}
