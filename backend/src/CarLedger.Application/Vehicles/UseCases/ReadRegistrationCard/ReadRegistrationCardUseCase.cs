using System.Text.Json;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Text;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ReadRegistrationCard;

/// <summary>
/// First step of creating a vehicle: reads the registration card with the AI, keeps its pictures (encrypted) and the
/// reading as a card waiting for its vehicle, and returns what the form starts from. A class outside v1 is refused
/// here, before the user fills anything. Nothing is stored when the file is not valid or the AI cannot read it.
/// </summary>
public class ReadRegistrationCardUseCase(
    DocumentFilePreparer filePreparer,
    RegistrationCardReader reader,
    FileStorage fileStorage,
    VehicleRules rules,
    IReadOnlyRepository<Municipality> municipalities,
    IRepository<Document> documents,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<CardReadingOutput>> ExecuteAsync(
        Guid actorId,
        ReadRegistrationCardInput input,
        CancellationToken cancellationToken)
    {
        if (input.Front is null)
        {
            return Result<CardReadingOutput>.Failure(Error.Validation("document.invalid_file", "Sube la foto del frente de la tarjeta de propiedad."));
        }

        List<UploadedFile> files = [input.Front];
        if (input.Back is not null)
        {
            files.Add(input.Back);
        }

        Result<IReadOnlyList<AiImage>> preparedImages = filePreparer.PrepareImages(files);
        if (preparedImages.Error is not null)
        {
            return Result<CardReadingOutput>.Failure(preparedImages.Error);
        }

        Result<RegistrationCardReading> reading = await reader.ReadAsync(preparedImages.Value!, cancellationToken);
        if (reading.Error is not null)
        {
            return Result<CardReadingOutput>.Failure(reading.Error);
        }

        RegistrationCardReading card = reading.Value!;
        RegistrationCardFields fields = RegistrationCardFields.From(card);

        bool isOutsideV1 = rules.IsUnsupportedClass(card.VehicleClass)
            || (fields.VehicleClass is not null && !rules.IsKnownClass(card.VehicleClass));
        if (isOutsideV1)
        {
            return Result<CardReadingOutput>.Failure(Error.Validation(
                "vehicle.type_not_supported",
                "Por ahora CarLedger no registra este tipo de vehículo (tractocamiones, maquinaria, vehículos agrícolas, cuatrimotos y similares)."));
        }

        string frontFileKey = await fileStorage.SaveAsync(input.Front.Content, cancellationToken);
        string? backFileKey = null;
        if (input.Back is not null)
        {
            backFileKey = await fileStorage.SaveAsync(input.Back.Content, cancellationToken);
        }

        Document document = new()
        {
            UserId = actorId,
            OwnerType = DocumentOwnerType.User,
            OwnerId = actorId,
            Type = DocumentType.RegistrationCard,
            FrontFileKey = frontFileKey,
            BackFileKey = backFileKey,
            ReadFieldsJson = JsonSerializer.Serialize(card),
            UploadedAt = DateTimeOffset.UtcNow
        };

        documents.Add(document);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<VehicleTypeOption> typeOptions = FindTypeOptions(fields);
        Municipality? suggestedMunicipality = await SuggestMunicipalityAsync(fields.TransitAuthority, cancellationToken);
        RegistrationCardForm emptyForm = new(null, null, null, null, null, null, null, null);
        List<string> unreadFields = VerifyRegistrationCard.Verify(card, emptyForm, rules.MustMatch).UnreadFields.ToList();

        CardReadingOutput output = new(
            document.Id,
            fields,
            typeOptions,
            suggestedMunicipality?.Id,
            suggestedMunicipality?.Name,
            unreadFields);

        return Result<CardReadingOutput>.Success(output);
    }

    private List<VehicleTypeOption> FindTypeOptions(RegistrationCardFields fields)
    {
        if (fields.Service is null)
        {
            return [];
        }

        List<VehicleTypeOption> options = rules.FindTypes(fields.VehicleClass, fields.Service.Value)
            .Select(type => new VehicleTypeOption(type.Code, type.Name))
            .ToList();

        return options;
    }

    /// <summary>
    /// The municipality whose name appears in the card's transit office text ("SECRETARIA DE TRANSITO DE ITAGUI"):
    /// only a suggestion, the user always confirms it because it decides the legal rules.
    /// </summary>
    private async Task<Municipality?> SuggestMunicipalityAsync(string? transitAuthority, CancellationToken cancellationToken)
    {
        string normalizedAuthority = TextNormalizer.Normalize(transitAuthority);
        if (normalizedAuthority.Length == 0)
        {
            return null;
        }

        List<Municipality> matches = await municipalities.Query()
            .Where(municipality => municipality.NormalizedName.Length >= 4 && normalizedAuthority.Contains(municipality.NormalizedName))
            .OrderByDescending(municipality => municipality.NormalizedName.Length)
            .Take(2)
            .ToListAsync(cancellationToken);

        bool isClearWinner = matches.Count == 1
            || (matches.Count == 2 && matches[0].NormalizedName.Length > matches[1].NormalizedName.Length);
        if (!isClearWinner)
        {
            return null;
        }

        return matches[0];
    }
}
