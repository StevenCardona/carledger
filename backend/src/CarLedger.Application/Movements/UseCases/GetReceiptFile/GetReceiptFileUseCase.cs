using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements.UseCases.GetReceiptFile;

/// <summary>
/// Gives the receipt of a fuel log or expense back to its owner, decrypted. Any other id is a 404.
/// </summary>
public class GetReceiptFileUseCase(
    ReceiptOwner receiptOwner,
    IReadOnlyRepository<Attachment> attachments,
    FileStorage fileStorage)
{
    public async Task<Result<DocumentFileOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        AttachmentOwnerType ownerType,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        bool ownerExists = await receiptOwner.ExistsAsync(actorId, vehicleId, ownerType, ownerId, cancellationToken);
        if (!ownerExists)
        {
            return Result<DocumentFileOutput>.Failure(MovementErrors.ReceiptNotFound());
        }

        Attachment? receipt = await attachments.Query()
            .Where(attachment => attachment.OwnerType == ownerType && attachment.OwnerId == ownerId)
            .OrderByDescending(attachment => attachment.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
        if (receipt is null)
        {
            return Result<DocumentFileOutput>.Failure(MovementErrors.ReceiptNotFound());
        }

        byte[]? content = await fileStorage.ReadAsync(receipt.FileKey, cancellationToken);
        if (content is null)
        {
            return Result<DocumentFileOutput>.Failure(MovementErrors.ReceiptNotFound());
        }

        DocumentFileOutput output = new(content, receipt.ContentType);

        return Result<DocumentFileOutput>.Success(output);
    }
}
