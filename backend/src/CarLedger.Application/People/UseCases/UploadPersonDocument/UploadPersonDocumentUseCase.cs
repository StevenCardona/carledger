using System.Text.Json;
using CarLedger.Application.People.Rules;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Database.Shared.Security;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.People.UseCases.UploadPersonDocument;

/// <summary>
/// Reads a person's ID card or licence and applies it in one step (BC-08 decisions): fills what the person lacks,
/// sets the licence categories and due dates, and reports what differs from the typed data without blocking (KB §5.3).
/// The new document becomes the current one of its type; older ones stay in the history.
/// </summary>
public class UploadPersonDocumentUseCase(
    DocumentFilePreparer filePreparer,
    IdentityCardReader identityCardReader,
    DrivingLicenceReader drivingLicenceReader,
    FileStorage fileStorage,
    IRepository<Person> people,
    IRepository<Document> documents,
    IUnitOfWork unitOfWork,
    DataProtector protector,
    PersonDetailReader detailReader)
{
    public async Task<Result<PersonDocumentUploadOutput>> ExecuteAsync(
        Guid actorId,
        Guid personId,
        UploadPersonDocumentInput input,
        CancellationToken cancellationToken)
    {
        Person? person = await people.GetByIdAsync(personId, cancellationToken);
        if (person is null || person.UserId != actorId)
        {
            return Result<PersonDocumentUploadOutput>.Failure(PersonErrors.NotFound());
        }

        if (person.IsGenericClient)
        {
            return Result<PersonDocumentUploadOutput>.Failure(PersonErrors.GenericLocked());
        }

        bool isPersonDocument = input.Type is DocumentType.IdentityCard or DocumentType.DrivingLicence;
        if (!isPersonDocument)
        {
            return Result<PersonDocumentUploadOutput>.Failure(Error.Validation(
                "document.invalid_type", "Elige si es la cédula o la licencia de conducción.", new { field = "type" }));
        }

        if (input.Front is null)
        {
            return Result<PersonDocumentUploadOutput>.Failure(Error.Validation("document.invalid_file", "Sube la foto del frente del documento."));
        }

        List<UploadedFile> files = [input.Front];
        if (input.Back is not null)
        {
            files.Add(input.Back);
        }

        Result<IReadOnlyList<AiImage>> preparedImages = filePreparer.PrepareImages(files);
        if (preparedImages.Error is not null)
        {
            return Result<PersonDocumentUploadOutput>.Failure(preparedImages.Error);
        }

        Result<PersonDocumentReading> reading = await ReadAsync(input.Type!.Value, preparedImages.Value!, cancellationToken);
        if (reading.Error is not null)
        {
            return Result<PersonDocumentUploadOutput>.Failure(reading.Error);
        }

        PersonDocumentComparison comparison = ComparePersonDocument.Compare(person, reading.Value!);
        List<DocumentDifferenceOutput> differences = comparison.Differences;
        await ApplyAsync(person, comparison, differences, actorId, cancellationToken);

        Document document = await SaveDocumentAsync(actorId, person, input, reading.Value!, differences, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        PersonDetailOutput detail = (await detailReader.ReadAsync(actorId, personId, cancellationToken))!;
        PersonDocumentOutput documentOutput = new(document.Id, document.Type, document.UploadedAt, document.IsCurrent);
        PersonDocumentUploadOutput output = new(documentOutput, differences, detail);

        return Result<PersonDocumentUploadOutput>.Success(output);
    }

    private async Task<Result<PersonDocumentReading>> ReadAsync(
        DocumentType type,
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        if (type == DocumentType.IdentityCard)
        {
            Result<IdentityCardReading> identityCard = await identityCardReader.ReadAsync(images, cancellationToken);
            if (identityCard.Error is not null)
            {
                return Result<PersonDocumentReading>.Failure(identityCard.Error);
            }

            PersonDocumentReading fromIdentityCard = PersonDocumentReadingParser.FromIdentityCard(identityCard.Value!);

            return Result<PersonDocumentReading>.Success(fromIdentityCard);
        }

        Result<DrivingLicenceReading> licence = await drivingLicenceReader.ReadAsync(images, cancellationToken);
        if (licence.Error is not null)
        {
            return Result<PersonDocumentReading>.Failure(licence.Error);
        }

        PersonDocumentReading fromLicence = PersonDocumentReadingParser.FromDrivingLicence(licence.Value!);

        return Result<PersonDocumentReading>.Success(fromLicence);
    }

    private async Task ApplyAsync(
        Person person,
        PersonDocumentComparison comparison,
        List<DocumentDifferenceOutput> differences,
        Guid actorId,
        CancellationToken cancellationToken)
    {
        if (comparison.DocumentNumberToFill is not null && comparison.DocumentTypeToFill is not null)
        {
            Person candidate = new()
            {
                Id = person.Id,
                DocumentType = comparison.DocumentTypeToFill,
                DocumentNumberHash = protector.ComputeBlindIndex(comparison.DocumentNumberToFill)
            };
            bool isTaken = await PersonQueries.IsDocumentTakenAsync(people, actorId, candidate, cancellationToken);
            if (isTaken)
            {
                // Another person of the account has that number: report it instead of filling it.
                differences.Add(new DocumentDifferenceOutput("documentNumber", person.DocumentNumber, comparison.DocumentNumberToFill));
            }
            else
            {
                person.DocumentType = candidate.DocumentType;
                person.DocumentNumber = comparison.DocumentNumberToFill;
                person.DocumentNumberHash = candidate.DocumentNumberHash;
            }
        }

        if (comparison.LicenceNumberToFill is not null)
        {
            person.LicenceNumber = comparison.LicenceNumberToFill;
        }

        if (comparison.LicenceCategoriesToSet is not null)
        {
            person.LicenceCategories = comparison.LicenceCategoriesToSet;
        }
    }

    private async Task<Document> SaveDocumentAsync(
        Guid actorId,
        Person person,
        UploadPersonDocumentInput input,
        PersonDocumentReading reading,
        List<DocumentDifferenceOutput> differences,
        CancellationToken cancellationToken)
    {
        List<Guid> previousIds = await documents.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.Person
                && document.OwnerId == person.Id
                && document.Type == input.Type
                && document.IsCurrent)
            .Select(document => document.Id)
            .ToListAsync(cancellationToken);
        foreach (Guid previousId in previousIds)
        {
            Document previous = (await documents.GetByIdAsync(previousId, cancellationToken))!;
            previous.IsCurrent = false;
        }

        string frontFileKey = await fileStorage.SaveAsync(input.Front!.Content, cancellationToken);
        string? backFileKey = null;
        if (input.Back is not null)
        {
            backFileKey = await fileStorage.SaveAsync(input.Back.Content, cancellationToken);
        }

        DateTimeOffset now = DateTimeOffset.UtcNow;
        Document document = new()
        {
            UserId = actorId,
            OwnerType = DocumentOwnerType.Person,
            OwnerId = person.Id,
            Type = input.Type!.Value,
            FrontFileKey = frontFileKey,
            BackFileKey = backFileKey,
            ReadFieldsJson = JsonSerializer.Serialize(reading),
            DifferencesJson = JsonSerializer.Serialize(differences),
            UploadedAt = now,
            ConfirmedAt = now,
            IsCurrent = true
        };
        documents.Add(document);

        return document;
    }
}
