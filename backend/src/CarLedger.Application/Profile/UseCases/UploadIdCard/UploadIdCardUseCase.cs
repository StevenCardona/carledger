using System.Text.Json;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Profile.UseCases.UploadIdCard;

/// <summary>
/// Reads a cédula with the AI and keeps the files (encrypted) and the read fields as a document waiting for the user's
/// confirmation. Nothing is stored when the file is not valid or the AI cannot read it.
/// </summary>
public class UploadIdCardUseCase(
    DocumentFilePreparer filePreparer,
    IdentityCardReader reader,
    FileStorage fileStorage,
    IRepository<Document> documents,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<IdCardOutput>> ExecuteAsync(Guid actorId, UploadIdCardInput input, CancellationToken cancellationToken)
    {
        if (input.Front is null)
        {
            return Result<IdCardOutput>.Failure(Error.Validation("document.invalid_file", "Sube la foto del frente de tu cédula."));
        }

        List<UploadedFile> files = [input.Front];
        if (input.Back is not null)
        {
            files.Add(input.Back);
        }

        Result<IReadOnlyList<AiImage>> preparedImages = filePreparer.PrepareImages(files);
        if (preparedImages.Error is not null)
        {
            return Result<IdCardOutput>.Failure(preparedImages.Error);
        }

        Result<IdentityCardReading> reading = await reader.ReadAsync(preparedImages.Value!, cancellationToken);
        if (reading.Error is not null)
        {
            return Result<IdCardOutput>.Failure(reading.Error);
        }

        string frontFileKey = await fileStorage.SaveAsync(input.Front.Content, cancellationToken);
        string? backFileKey = null;
        if (input.Back is not null)
        {
            backFileKey = await fileStorage.SaveAsync(input.Back.Content, cancellationToken);
        }

        IdCardFields fields = new(
            reading.Value!.DocumentNumber,
            reading.Value.LastNames,
            reading.Value.FirstNames,
            reading.Value.BirthDate);

        Document document = new()
        {
            UserId = actorId,
            OwnerType = DocumentOwnerType.User,
            OwnerId = actorId,
            Type = DocumentType.IdentityCard,
            FrontFileKey = frontFileKey,
            BackFileKey = backFileKey,
            ReadFieldsJson = JsonSerializer.Serialize(fields),
            UploadedAt = DateTimeOffset.UtcNow
        };

        documents.Add(document);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        IdCardOutput output = new(
            document.Id,
            document.UploadedAt,
            fields.DocumentNumber,
            fields.LastNames,
            fields.FirstNames,
            fields.BirthDate);

        return Result<IdCardOutput>.Success(output);
    }
}
