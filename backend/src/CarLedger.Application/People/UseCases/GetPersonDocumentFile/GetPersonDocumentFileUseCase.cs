using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People.UseCases.GetPersonDocumentFile;

/// <summary>
/// The picture of a person's ID card or licence, only for the account owner.
/// </summary>
public class GetPersonDocumentFileUseCase(
    IReadOnlyRepository<Person> people,
    IReadOnlyRepository<Document> documents,
    FileStorage fileStorage)
{
    public async Task<Result<DocumentFileOutput>> ExecuteAsync(
        Guid actorId,
        Guid personId,
        Guid documentId,
        DocumentSide side,
        CancellationToken cancellationToken)
    {
        bool isOwnPerson = await people.AnyAsync(person => person.Id == personId && person.UserId == actorId, cancellationToken);
        if (!isOwnPerson)
        {
            return Result<DocumentFileOutput>.Failure(PersonErrors.NotFound());
        }

        Document? document = await documents.Query()
            .Where(candidate => candidate.Id == documentId
                && candidate.OwnerType == DocumentOwnerType.Person
                && candidate.OwnerId == personId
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
