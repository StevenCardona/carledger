using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Profile.UseCases.ConfirmIdCard;

/// <summary>
/// The user accepts the fields read from a cédula. The document becomes the current one and the previous current one
/// stays as history. The document number goes to the profile (KB §5.5). What the user changed is kept as differences.
/// </summary>
public class ConfirmIdCardUseCase(
    IReadOnlyRepository<Document> readDocuments,
    IReadOnlyRepository<User> readUsers,
    IRepository<Document> documents,
    IRepository<User> users,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<IdCardOutput>> ExecuteAsync(
        Guid actorId,
        Guid documentId,
        ConfirmIdCardInput input,
        CancellationToken cancellationToken)
    {
        string documentNumber = input.DocumentNumber?.Trim() ?? string.Empty;
        if (documentNumber.Length == 0)
        {
            return Result<IdCardOutput>.Failure(Error.Validation("document.number_required", "Escribe el número de tu cédula."));
        }

        Document? document = await readDocuments.GetByIdAsync(documentId, cancellationToken);
        bool isOwnIdCard = document is not null
            && document.OwnerType == DocumentOwnerType.User
            && document.OwnerId == actorId
            && document.Type == DocumentType.IdentityCard;
        if (!isOwnIdCard)
        {
            return Result<IdCardOutput>.Failure(Error.NotFound("document.not_found", "No encontramos ese documento."));
        }

        if (document!.ConfirmedAt is not null)
        {
            return Result<IdCardOutput>.Failure(Error.Conflict("document.already_confirmed", "Ese documento ya fue confirmado."));
        }

        User? user = await readUsers.GetByIdAsync(actorId, cancellationToken);
        if (user is null)
        {
            return Result<IdCardOutput>.Failure(Error.NotFound("profile.not_found", "No encontramos tu perfil."));
        }

        IdCardFields readFields = JsonSerializer.Deserialize<IdCardFields>(document.ReadFieldsJson!)!;
        IdCardFields confirmedFields = new(
            documentNumber,
            Clean(input.LastNames),
            Clean(input.FirstNames),
            Clean(input.BirthDate));

        await RetirePreviousIdCardsAsync(actorId, document.Id, cancellationToken);

        document.ReadFieldsJson = JsonSerializer.Serialize(confirmedFields);
        document.DifferencesJson = JsonSerializer.Serialize(FindDifferences(readFields, confirmedFields));
        document.IsCurrent = true;
        document.ConfirmedAt = DateTimeOffset.UtcNow;
        documents.Update(document);

        user.IdentityDocumentNumber = documentNumber;
        bool hasName = !string.IsNullOrWhiteSpace(user.FullName);
        if (!hasName)
        {
            user.FullName = BuildFullName(confirmedFields);
        }

        users.Update(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        IdCardOutput output = new(
            document.Id,
            document.UploadedAt,
            confirmedFields.DocumentNumber,
            confirmedFields.LastNames,
            confirmedFields.FirstNames,
            confirmedFields.BirthDate);

        return Result<IdCardOutput>.Success(output);
    }

    private async Task RetirePreviousIdCardsAsync(Guid actorId, Guid newDocumentId, CancellationToken cancellationToken)
    {
        List<Guid> previousIds = await readDocuments.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.User
                && document.OwnerId == actorId
                && document.Type == DocumentType.IdentityCard
                && document.IsCurrent
                && document.Id != newDocumentId)
            .Select(document => document.Id)
            .ToListAsync(cancellationToken);

        foreach (Guid previousId in previousIds)
        {
            Document? previous = await readDocuments.GetByIdAsync(previousId, cancellationToken);
            previous!.IsCurrent = false;
            documents.Update(previous);
        }
    }

    private static Dictionary<string, FieldDifference> FindDifferences(IdCardFields read, IdCardFields confirmed)
    {
        Dictionary<string, FieldDifference> differences = [];

        AddIfDifferent(differences, "documentNumber", read.DocumentNumber, confirmed.DocumentNumber);
        AddIfDifferent(differences, "lastNames", read.LastNames, confirmed.LastNames);
        AddIfDifferent(differences, "firstNames", read.FirstNames, confirmed.FirstNames);
        AddIfDifferent(differences, "birthDate", read.BirthDate, confirmed.BirthDate);

        return differences;
    }

    private static void AddIfDifferent(Dictionary<string, FieldDifference> differences, string field, string? read, string? confirmed)
    {
        if (read != confirmed)
        {
            differences[field] = new FieldDifference(read, confirmed);
        }
    }

    private static string? BuildFullName(IdCardFields fields)
    {
        string fullName = $"{fields.FirstNames} {fields.LastNames}".Trim();
        if (fullName.Length == 0)
        {
            return null;
        }

        return fullName;
    }

    private static string? Clean(string? value)
    {
        string trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }
}
