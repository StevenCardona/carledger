using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.GetVehiclePhotoFile;

/// <summary>
/// Gives a vehicle photo back to its owner, decrypted. Any other id is a 404.
/// </summary>
public class GetVehiclePhotoFileUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<VehiclePhoto> photos,
    FileStorage fileStorage)
{
    public async Task<Result<DocumentFileOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, Guid photoId, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<DocumentFileOutput>.Failure(VehicleErrors.NotFound());
        }

        VehiclePhoto? photo = await photos.Query()
            .Where(candidate => candidate.Id == photoId && candidate.VehicleId == vehicleId)
            .FirstOrDefaultAsync(cancellationToken);
        if (photo is null)
        {
            return Result<DocumentFileOutput>.Failure(VehicleErrors.PhotoNotFound());
        }

        byte[]? content = await fileStorage.ReadAsync(photo.FileKey, cancellationToken);
        if (content is null)
        {
            return Result<DocumentFileOutput>.Failure(VehicleErrors.PhotoNotFound());
        }

        DocumentFileOutput output = new(content, photo.ContentType);

        return Result<DocumentFileOutput>.Success(output);
    }
}
