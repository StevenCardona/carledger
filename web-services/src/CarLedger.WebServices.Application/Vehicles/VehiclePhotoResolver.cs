using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>Resolves short-lived read URLs for vehicle_photo attachments.</summary>
internal static class VehiclePhotoResolver
{
    public static async Task<string?> ResolveUrlAsync(
        IReadOnlyRepository<Attachment> attachmentReadRepository,
        IObjectStorage objectStorage,
        Guid vehicleId,
        CancellationToken cancellationToken)
    {
        var photos = await attachmentReadRepository.ListAsync(
            attachment =>
                attachment.VehicleId == vehicleId
                && attachment.AttachmentType == AttachmentTypes.VehiclePhoto,
            cancellationToken);

        var latest = photos
            .OrderByDescending(attachment => attachment.CreatedAt)
            .ThenByDescending(attachment => attachment.Id)
            .FirstOrDefault();
        if (latest is null)
        {
            return null;
        }

        return await objectStorage.CreateReadUrlAsync(
            new ObjectReadUrlRequest
            {
                StorageKey = latest.StorageKey,
                AttachmentId = latest.Id,
                Ttl = TimeSpan.FromMinutes(AttachmentContentTypes.PresignMinutes)
            },
            cancellationToken);
    }

    public static async Task<IReadOnlyDictionary<Guid, string>> ResolveUrlsAsync(
        IReadOnlyRepository<Attachment> attachmentReadRepository,
        IObjectStorage objectStorage,
        IReadOnlyCollection<Guid> vehicleIds,
        CancellationToken cancellationToken)
    {
        if (vehicleIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var idSet = vehicleIds.ToHashSet();
        var photos = await attachmentReadRepository.ListAsync(
            attachment =>
                idSet.Contains(attachment.VehicleId)
                && attachment.AttachmentType == AttachmentTypes.VehiclePhoto,
            cancellationToken);

        var latestByVehicle = photos
            .GroupBy(attachment => attachment.VehicleId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .OrderByDescending(attachment => attachment.CreatedAt)
                    .ThenByDescending(attachment => attachment.Id)
                    .First());

        var result = new Dictionary<Guid, string>(latestByVehicle.Count);
        foreach (var (vehicleId, attachment) in latestByVehicle)
        {
            var url = await objectStorage.CreateReadUrlAsync(
                new ObjectReadUrlRequest
                {
                    StorageKey = attachment.StorageKey,
                    AttachmentId = attachment.Id,
                    Ttl = TimeSpan.FromMinutes(AttachmentContentTypes.PresignMinutes)
                },
                cancellationToken);
            result[vehicleId] = url;
        }

        return result;
    }
}
