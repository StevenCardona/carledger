using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles;

internal static class VehicleOwnershipAccess
{
    public static async Task<VehicleOwnership?> FindActiveAsync(
        IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
        Guid vehicleId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var matches = await ownershipReadRepository.ListAsync(
            ownership =>
                ownership.VehicleId == vehicleId
                && ownership.UserId == userId
                && ownership.EndedOn == null,
            cancellationToken);
        return matches.FirstOrDefault();
    }

    public static async Task<IReadOnlyList<VehicleOwnership>> ListActiveForUserAsync(
        IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await ownershipReadRepository.ListAsync(
            ownership => ownership.UserId == userId && ownership.EndedOn == null,
            cancellationToken);
    }
}
