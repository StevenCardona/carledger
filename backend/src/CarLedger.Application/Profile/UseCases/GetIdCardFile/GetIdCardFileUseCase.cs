using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Profile.UseCases.GetIdCardFile;

/// <summary>
/// Gives a cédula picture back to its owner, decrypted. Only the owner can get it; any other id is a 404.
/// </summary>
public class GetIdCardFileUseCase(IReadOnlyRepository<Document> documents, FileStorage fileStorage)
{
    public async Task<Result<DocumentFileOutput>> ExecuteAsync(
        Guid actorId,
        Guid documentId,
        DocumentSide side,
        CancellationToken cancellationToken)
    {
        Document? document = await documents.GetByIdAsync(documentId, cancellationToken);
        bool isOwnIdCard = document is not null
            && document.OwnerType == DocumentOwnerType.User
            && document.OwnerId == actorId
            && document.Type == DocumentType.IdentityCard;
        if (!isOwnIdCard)
        {
            return NotFound();
        }

        string? fileKey = side == DocumentSide.Front ? document!.FrontFileKey : document!.BackFileKey;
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
