using CarLedger.Application.Maintenance;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Movements.UseCases.UploadReceipt;

/// <summary>
/// Saves the receipt picture (or PDF invoice) of a fuel log or expense, encrypted. One receipt per movement:
/// a new one replaces the old one.
/// </summary>
public class UploadReceiptUseCase(
    ReceiptOwner receiptOwner,
    IRepository<Attachment> attachments,
    IUnitOfWork unitOfWork,
    FileStorage fileStorage,
    IOptions<FileStorageSettings> settings)
{
    public async Task<Result<ReceiptOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        AttachmentOwnerType ownerType,
        Guid ownerId,
        UploadedFile? file,
        CancellationToken cancellationToken)
    {
        bool ownerExists = await receiptOwner.ExistsAsync(actorId, vehicleId, ownerType, ownerId, cancellationToken);
        if (!ownerExists)
        {
            Error notFound = ownerType switch
            {
                AttachmentOwnerType.FuelLog => MovementErrors.FuelLogNotFound(),
                AttachmentOwnerType.MaintenanceRecord => MaintenanceErrors.NotFound(),
                _ => MovementErrors.ExpenseNotFound()
            };

            return Result<ReceiptOutput>.Failure(notFound);
        }

        byte[] content = file?.Content ?? [];
        bool hasAcceptedSize = content.Length > 0 && content.Length <= settings.Value.MaxFileBytes;
        UploadedFileKind? kind = hasAcceptedSize ? UploadedFileChecker.Detect(content) : null;
        if (kind is null)
        {
            return Result<ReceiptOutput>.Failure(MovementErrors.InvalidReceipt());
        }

        // Query() is not tracked; GetByIdAsync gives the tracked one to remove (soft delete, the file stays).
        List<Guid> previousIds = await attachments.Query()
            .Where(attachment => attachment.OwnerType == ownerType && attachment.OwnerId == ownerId)
            .Select(attachment => attachment.Id)
            .ToListAsync(cancellationToken);
        foreach (Guid previousId in previousIds)
        {
            Attachment? previous = await attachments.GetByIdAsync(previousId, cancellationToken);
            attachments.Remove(previous!);
        }

        string fileKey = await fileStorage.SaveAsync(content, cancellationToken);
        Attachment receipt = new()
        {
            UserId = actorId,
            OwnerType = ownerType,
            OwnerId = ownerId,
            FileKey = fileKey,
            ContentType = UploadedFileChecker.GetContentType(kind.Value),
            Kind = AttachmentKind.Receipt
        };

        attachments.Add(receipt);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        ReceiptOutput output = new(receipt.Id, receipt.ContentType);

        return Result<ReceiptOutput>.Success(output);
    }
}
