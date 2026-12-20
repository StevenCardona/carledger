using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.DeleteVehiclePhoto;

/// <summary>
/// Removes a photo and its file. When the cover is removed, the next photo becomes the cover.
/// </summary>
public class DeleteVehiclePhotoUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<VehiclePhoto> photos,
    IUnitOfWork unitOfWork,
    FileStorage fileStorage)
{
    public async Task<Result> ExecuteAsync(Guid actorId, Guid vehicleId, Guid photoId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result.Failure(VehicleErrors.NotFound());
        }

        List<VehiclePhoto> vehiclePhotos = await photos.Query()
            .Where(photo => photo.VehicleId == vehicleId)
            .OrderBy(photo => photo.SortOrder)
            .ToListAsync(cancellationToken);
        VehiclePhoto? removed = vehiclePhotos.FirstOrDefault(photo => photo.Id == photoId);
        if (removed is null)
        {
            return Result.Failure(VehicleErrors.PhotoNotFound());
        }

        photos.Remove(removed);

        if (removed.IsCover)
        {
            VehiclePhoto? nextCover = vehiclePhotos.FirstOrDefault(photo => photo.Id != photoId);
            if (nextCover is not null)
            {
                nextCover.IsCover = true;
                photos.Update(nextCover);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        fileStorage.Delete(removed.FileKey);

        return Result.Success();
    }
}
