using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Vehicles.UseCases.AddVehiclePhoto;

/// <summary>
/// Adds a photo to a vehicle: JPG, PNG or WebP, up to 5 per vehicle (D-33). The first one becomes the cover.
/// The file is stored encrypted.
/// </summary>
public class AddVehiclePhotoUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<VehiclePhoto> photos,
    IUnitOfWork unitOfWork,
    FileStorage fileStorage,
    IOptions<FileStorageSettings> settings)
{
    public const int MaxPhotos = 5;

    public async Task<Result<VehiclePhotoOutput>> ExecuteAsync(Guid actorId, Guid vehicleId, AddVehiclePhotoInput input, CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<VehiclePhotoOutput>.Failure(VehicleErrors.NotFound());
        }

        Result<UploadedFileKind> kind = CheckFile(input);
        if (kind.Error is not null)
        {
            return Result<VehiclePhotoOutput>.Failure(kind.Error);
        }

        List<int> sortOrders = await photos.Query()
            .Where(photo => photo.VehicleId == vehicleId)
            .Select(photo => photo.SortOrder)
            .ToListAsync(cancellationToken);
        if (sortOrders.Count >= MaxPhotos)
        {
            Error limit = Error.Validation("vehicle.photo_limit", "Un vehículo puede tener hasta 5 fotos. Quita una para subir otra.");

            return Result<VehiclePhotoOutput>.Failure(limit);
        }

        string fileKey = await fileStorage.SaveAsync(input.File!.Content, cancellationToken);
        bool isFirstPhoto = sortOrders.Count == 0;
        int nextSortOrder = isFirstPhoto ? 0 : sortOrders.Max() + 1;

        VehiclePhoto photo = new()
        {
            VehicleId = vehicleId,
            FileKey = fileKey,
            ContentType = UploadedFileChecker.GetContentType(kind.Value),
            SortOrder = nextSortOrder,
            IsCover = isFirstPhoto
        };

        photos.Add(photo);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        VehiclePhotoOutput output = new(photo.Id, photo.IsCover);

        return Result<VehiclePhotoOutput>.Success(output);
    }

    private Result<UploadedFileKind> CheckFile(AddVehiclePhotoInput input)
    {
        byte[] content = input.File?.Content ?? [];
        bool hasAcceptedSize = content.Length > 0 && content.Length <= settings.Value.MaxFileBytes;
        UploadedFileKind? kind = hasAcceptedSize ? UploadedFileChecker.Detect(content) : null;
        bool isPicture = kind is UploadedFileKind.Jpeg or UploadedFileKind.Png or UploadedFileKind.Webp;
        if (!isPicture)
        {
            Error invalid = Error.Validation(
                "vehicle.invalid_photo",
                "La foto no sirve. Sube una imagen JPG, PNG o WebP de hasta 5 MB.");

            return Result<UploadedFileKind>.Failure(invalid);
        }

        return Result<UploadedFileKind>.Success(kind!.Value);
    }
}
