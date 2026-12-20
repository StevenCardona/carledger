using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.SetCoverPhoto;

/// <summary>
/// Makes one photo the cover of its vehicle; the previous cover stops being it.
/// </summary>
public class SetCoverPhotoUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<VehiclePhoto> photos,
    IUnitOfWork unitOfWork)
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
            .ToListAsync(cancellationToken);
        bool photoExists = vehiclePhotos.Any(photo => photo.Id == photoId);
        if (!photoExists)
        {
            return Result.Failure(VehicleErrors.PhotoNotFound());
        }

        foreach (VehiclePhoto photo in vehiclePhotos)
        {
            bool shouldBeCover = photo.Id == photoId;
            if (photo.IsCover != shouldBeCover)
            {
                photo.IsCover = shouldBeCover;
                photos.Update(photo);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
