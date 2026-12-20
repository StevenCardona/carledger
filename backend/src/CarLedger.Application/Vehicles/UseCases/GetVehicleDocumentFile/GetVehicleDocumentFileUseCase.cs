using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.GetVehicleDocumentFile;

/// <summary>
/// Gives a picture of a vehicle's registration card back to its owner, decrypted. Any other id is a 404.
/// </summary>
public class GetVehicleDocumentFileUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<Document> documents,
    FileStorage fileStorage)
{
    public async Task<Result<DocumentFileOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        Guid documentId,
        DocumentSide side,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<DocumentFileOutput>.Failure(VehicleErrors.NotFound());
        }

        Document? document = await documents.Query()
            .Where(candidate => candidate.Id == documentId
                && candidate.OwnerType == DocumentOwnerType.Vehicle
                && candidate.OwnerId == vehicleId
                && candidate.Type == DocumentType.RegistrationCard
                && candidate.ConfirmedAt != null)
            .FirstOrDefaultAsync(cancellationToken);
        string? fileKey = side == DocumentSide.Front ? document?.FrontFileKey : document?.BackFileKey;
        if (fileKey is null)
        {
            return NotFound();
        }

        byte[]? content = await fileStorage.ReadAsync(fileKey, cancellationToken);
        UploadedFileKind? kind = content is null ? null : UploadedFileChecker.Detect(content);
        if (content is null || kind is null)
        {
            return NotFound();
        }

        DocumentFileOutput output = new(content, UploadedFileChecker.GetContentType(kind.Value));

        return Result<DocumentFileOutput>.Success(output);
    }

    private static Result<DocumentFileOutput> NotFound()
    {
        return Result<DocumentFileOutput>.Failure(Error.NotFound("document.not_found", "No encontramos ese documento."));
    }
}
