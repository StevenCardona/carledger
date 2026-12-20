using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;

/// <summary>
/// Card data changes only with a new registration card, read and verified like the first one (KB §4.6, D-34).
/// When it agrees, the vehicle takes the card's data and the previous card stays in the history.
/// </summary>
public class ReplaceRegistrationCardUseCase(
    VehicleRules rules,
    VehicleCatalogLookup catalogLookup,
    IReadOnlyRepository<User> users,
    IReadOnlyRepository<Municipality> municipalities,
    IRepository<Vehicle> vehicles,
    IRepository<Document> documents,
    IRepository<VehicleModality> modalities,
    IUnitOfWork unitOfWork,
    GetVehicleUseCase getVehicle)
{
    private const int OldestYear = 1950;

    public async Task<Result<VehicleDetailOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        ReplaceRegistrationCardInput input,
        CancellationToken cancellationToken)
    {
        Vehicle? vehicle = await vehicles.GetByIdAsync(vehicleId, cancellationToken);
        if (vehicle is null || vehicle.UserId != actorId)
        {
            return Fail(VehicleErrors.NotFound());
        }

        Document? cardDocument = await documents.GetByIdAsync(input.CardReadingId, cancellationToken);
        bool isOwnPendingCard = cardDocument is not null
            && cardDocument.UserId == actorId
            && cardDocument.OwnerType == DocumentOwnerType.User
            && cardDocument.Type == DocumentType.RegistrationCard
            && cardDocument.ConfirmedAt is null;
        if (!isOwnPendingCard)
        {
            return Fail(Error.NotFound("document.not_found", "No encontramos esa lectura de la tarjeta. Vuelve a subirla."));
        }

        RegistrationCardReading card = JsonSerializer.Deserialize<RegistrationCardReading>(cardDocument!.ReadFieldsJson!)!;
        RegistrationCardFields cardFields = RegistrationCardFields.From(card);

        RegistrationCardForm cardForm = new(
            input.Plate,
            input.VehicleClass,
            input.Service,
            input.Brand,
            input.Line,
            input.Year,
            input.DisplacementCc,
            input.Fuel);
        CardVerification verification = VerifyRegistrationCard.Verify(card, cardForm, rules.MustMatch);
        if (verification.UnreadFields.Count > 0)
        {
            return Fail(Error.Validation(
                "vehicle.card_unreadable",
                "No pudimos leer algunos datos de la tarjeta. Toma otra foto con buena luz y sin reflejos.",
                verification.UnreadFields));
        }

        if (verification.Differences.Count > 0)
        {
            return Fail(Error.Validation(
                "vehicle.card_mismatch",
                "Hay datos que no coinciden con tu tarjeta de propiedad. Corrígelos o toma otra foto.",
                verification.Differences));
        }

        string plate = cardFields.Plate!;
        ServiceType service = cardFields.Service!.Value;

        bool isValidYear = cardFields.Year >= OldestYear && cardFields.Year <= BogotaClock.Today().Year + 1;
        if (!isValidYear)
        {
            return Fail(Error.Validation("vehicle.invalid_year", "El modelo que dice la tarjeta no parece correcto. Toma otra foto."));
        }

        Error? plateError = await CheckPlateAsync(actorId, vehicle, plate, cancellationToken);
        if (plateError is not null)
        {
            return Fail(plateError);
        }

        VehicleType type = input.Type ?? vehicle.Type;
        List<VehicleTypeRule> allowedTypes = rules.FindTypes(cardFields.VehicleClass, service);
        bool isAllowedType = allowedTypes.Any(allowed => allowed.Code == type);
        if (!isAllowedType)
        {
            return Fail(Error.Validation("vehicle.type_not_allowed", "Elige qué tipo de vehículo es. Tiene que ser uno que corresponda a lo que dice la tarjeta."));
        }

        Guid municipalityId = input.RegistrationMunicipalityId ?? vehicle.RegistrationMunicipalityId;
        bool hasMunicipality = await municipalities.AnyAsync(municipality => municipality.Id == municipalityId, cancellationToken);
        if (!hasMunicipality)
        {
            return Fail(Error.Validation("vehicle.municipality_not_found", "Elige la ciudad donde está matriculado el vehículo."));
        }

        if (input.IsInMyName is null)
        {
            return Fail(Error.Validation("vehicle.in_my_name_required", "Dinos si el vehículo está a tu nombre."));
        }

        User? user = await users.GetByIdAsync(actorId, cancellationToken);
        Error? ownerError = CheckCardOwner.Check(input.IsInMyName, user, card);
        if (ownerError is not null)
        {
            return Fail(ownerError);
        }

        List<VehicleModality> currentModalities = await modalities.Query()
            .Where(modality => modality.VehicleId == vehicleId && modality.ValidTo == null)
            .ToListAsync(cancellationToken);
        Error? modalityError = ChooseModality(vehicle, input, type, service, currentModalities, out VehicleModality? newModality);
        if (modalityError is not null)
        {
            return Fail(modalityError);
        }

        CatalogMatch catalogMatch = await catalogLookup.FindAsync(cardFields.Brand!, cardFields.Line!, cancellationToken);
        ApplyCard(vehicle, card, cardFields, input, type, municipalityId, catalogMatch);
        vehicles.Update(vehicle);

        if (newModality is not null)
        {
            foreach (VehicleModality previous in currentModalities)
            {
                previous.ValidTo = newModality.ValidFrom;
                modalities.Update(previous);
            }

            modalities.Add(newModality);
        }

        await ReplaceCurrentCardAsync(vehicle, cardDocument, cancellationToken);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            bool takenByAnotherRequest = await vehicles.AnyAsync(
                existing => existing.UserId == actorId && existing.Plate == plate && existing.Id != vehicleId && existing.Status == VehicleStatus.Active,
                cancellationToken);
            if (!takenByAnotherRequest)
            {
                throw;
            }

            return Fail(PlateTaken());
        }

        Result<VehicleDetailOutput> detail = await getVehicle.ExecuteAsync(actorId, vehicleId, cancellationToken);

        return detail;
    }

    private async Task<Error?> CheckPlateAsync(Guid actorId, Vehicle vehicle, string plate, CancellationToken cancellationToken)
    {
        if (plate == vehicle.Plate)
        {
            return null;
        }

        bool plateTaken = await vehicles.AnyAsync(
            existing => existing.UserId == actorId && existing.Plate == plate && existing.Id != vehicle.Id && existing.Status == VehicleStatus.Active,
            cancellationToken);
        if (plateTaken)
        {
            return PlateTaken();
        }

        return null;
    }

    /// <summary>
    /// The current modality stays when it still fits the card's type and service; otherwise the user must send a new
    /// one, which starts today and leaves the previous one in the history.
    /// </summary>
    private Error? ChooseModality(
        Vehicle vehicle,
        ReplaceRegistrationCardInput input,
        VehicleType type,
        ServiceType service,
        List<VehicleModality> currentModalities,
        out VehicleModality? newModality)
    {
        newModality = null;

        Modality? currentCode = currentModalities.Select(modality => (Modality?)modality.Modality).FirstOrDefault();
        Modality? chosenCode = input.Modality ?? currentCode;
        ModalityRule? rule = chosenCode is null ? null : rules.FindModality(chosenCode.Value);
        bool isAllowed = rule is not null && rule.Service == service && rule.Types.Contains(type);
        if (!isAllowed)
        {
            return Error.Validation(
                "vehicle.modality_not_allowed",
                "Con esta tarjeta tienes que elegir a qué se dedica el vehículo. Tiene que ser una opción que corresponda a su tipo y servicio.");
        }

        if (input.Modality is not null)
        {
            newModality = VehicleModalityBuilder.Build(vehicle, rule!, input.ModalityDetails, BogotaClock.Today());
        }

        return null;
    }

    /// <summary>
    /// What the card shows wins; what it does not show keeps the vehicle's value.
    /// </summary>
    private static void ApplyCard(
        Vehicle vehicle,
        RegistrationCardReading card,
        RegistrationCardFields cardFields,
        ReplaceRegistrationCardInput input,
        VehicleType type,
        Guid municipalityId,
        CatalogMatch catalogMatch)
    {
        vehicle.Plate = cardFields.Plate!;
        vehicle.Type = type;
        vehicle.RuntClass = card.VehicleClass!.Trim();
        vehicle.Service = cardFields.Service!.Value;
        vehicle.MakeId = catalogMatch.MakeId;
        vehicle.ModelId = catalogMatch.ModelId;
        vehicle.MakeName = cardFields.Brand!;
        vehicle.LineName = cardFields.Line!;
        vehicle.Year = cardFields.Year!.Value;
        vehicle.RegistrationMunicipalityId = municipalityId;
        vehicle.RegistrationDate = cardFields.RegistrationDate ?? vehicle.RegistrationDate;
        vehicle.Fuel = cardFields.Fuel ?? vehicle.Fuel;
        vehicle.DisplacementCc = cardFields.DisplacementCc ?? vehicle.DisplacementCc;
        vehicle.Color = cardFields.Color ?? vehicle.Color;
        vehicle.BodyType = cardFields.BodyType ?? vehicle.BodyType;
        vehicle.Capacity = cardFields.Capacity ?? vehicle.Capacity;
        vehicle.Vin = cardFields.Vin ?? vehicle.Vin;
        vehicle.EngineNumber = cardFields.EngineNumber ?? vehicle.EngineNumber;
        vehicle.ChassisNumber = cardFields.ChassisNumber ?? vehicle.ChassisNumber;
        vehicle.SerialNumber = cardFields.SerialNumber ?? vehicle.SerialNumber;
        vehicle.TransitLicenceNumber = cardFields.TransitLicenceNumber ?? vehicle.TransitLicenceNumber;
        vehicle.TransitAuthority = cardFields.TransitAuthority ?? vehicle.TransitAuthority;
        vehicle.IsInUserName = input.IsInMyName;
        vehicle.OwnerName = Clean(card.OwnerName);
        vehicle.OwnerDocumentNumber = Clean(card.OwnerDocumentNumber);
    }

    /// <summary>
    /// The new card becomes the current one of the vehicle; the previous ones stay as history.
    /// </summary>
    private async Task ReplaceCurrentCardAsync(Vehicle vehicle, Document newCard, CancellationToken cancellationToken)
    {
        List<Document> previousCards = await documents.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.Vehicle
                && document.OwnerId == vehicle.Id
                && document.Type == DocumentType.RegistrationCard
                && document.IsCurrent)
            .ToListAsync(cancellationToken);

        foreach (Document previous in previousCards)
        {
            previous.IsCurrent = false;
            documents.Update(previous);
        }

        newCard.OwnerType = DocumentOwnerType.Vehicle;
        newCard.OwnerId = vehicle.Id;
        newCard.IsCurrent = true;
        newCard.ConfirmedAt = DateTimeOffset.UtcNow;
        documents.Update(newCard);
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

    private static Error PlateTaken()
    {
        return Error.Conflict("vehicle.plate_taken", "Ya tienes un vehículo activo con esa placa.");
    }

    private static Result<VehicleDetailOutput> Fail(Error error)
    {
        return Result<VehicleDetailOutput>.Failure(error);
    }
}
