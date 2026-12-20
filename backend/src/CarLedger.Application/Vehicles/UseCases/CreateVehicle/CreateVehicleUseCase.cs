using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Text;
using CarLedger.Application.Shared.Time;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.CreateVehicle;

/// <summary>
/// Second and last step of creating a vehicle. The vehicle is created only when the form agrees with the registration
/// card read in the first step (and, if it is in the user's name, the card owner is the user): there is no draft and
/// no way to save a difference. Creates the vehicle, its first odometer reading and its modality, and links the card.
/// </summary>
public class CreateVehicleUseCase(
    VehicleRules rules,
    IReadOnlyRepository<Document> readDocuments,
    IReadOnlyRepository<User> users,
    IReadOnlyRepository<Municipality> municipalities,
    IReadOnlyRepository<Vehicle> readVehicles,
    IReadOnlyRepository<VehicleMake> makes,
    IReadOnlyRepository<VehicleModel> models,
    IRepository<Document> documents,
    IRepository<Vehicle> vehicles,
    IRepository<OdometerReading> odometerReadings,
    IRepository<VehicleModality> modalities,
    IUnitOfWork unitOfWork)
{
    private const int MaxKm = 3_000_000;
    private const int OldestYear = 1950;

    public async Task<Result<VehicleCreatedOutput>> ExecuteAsync(Guid actorId, CreateVehicleInput input, CancellationToken cancellationToken)
    {
        Document? cardDocument = await readDocuments.GetByIdAsync(input.CardReadingId, cancellationToken);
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

        Error? invalidData = await CheckUserDataAsync(input, cardFields, cancellationToken);
        if (invalidData is not null)
        {
            return Fail(invalidData);
        }

        User? user = await users.GetByIdAsync(actorId, cancellationToken);
        Error? ownerError = CheckOwner(input.IsInMyName, user, card);
        if (ownerError is not null)
        {
            return Fail(ownerError);
        }

        string plate = cardFields.Plate!;
        bool plateTaken = await readVehicles.AnyAsync(
            vehicle => vehicle.UserId == actorId && vehicle.Plate == plate && vehicle.Status == VehicleStatus.Active,
            cancellationToken);
        if (plateTaken)
        {
            return Fail(PlateTaken());
        }

        Vehicle vehicle = await BuildVehicleAsync(actorId, input, card, cardFields, cancellationToken);
        DateOnly today = BogotaClock.Today();

        vehicles.Add(vehicle);
        odometerReadings.Add(new OdometerReading
        {
            Vehicle = vehicle,
            Km = input.Km!.Value,
            ReadingDate = today,
            Source = OdometerSource.Initial
        });
        modalities.Add(BuildModality(vehicle, input, cardFields, today));

        cardDocument.OwnerType = DocumentOwnerType.Vehicle;
        cardDocument.OwnerId = vehicle.Id;
        cardDocument.IsCurrent = true;
        cardDocument.ConfirmedAt = DateTimeOffset.UtcNow;
        documents.Update(cardDocument);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            bool takenByAnotherRequest = await readVehicles.AnyAsync(
                existing => existing.UserId == actorId && existing.Plate == plate && existing.Status == VehicleStatus.Active,
                cancellationToken);
            if (!takenByAnotherRequest)
            {
                throw;
            }

            return Fail(PlateTaken());
        }

        VehicleCreatedOutput output = new(
            vehicle.Id,
            vehicle.Plate,
            vehicle.MakeName,
            vehicle.LineName,
            vehicle.Year,
            vehicle.Type,
            input.IsInMyName == true);

        return Result<VehicleCreatedOutput>.Success(output);
    }

    /// <summary>
    /// What the card does not decide: type, modality, municipality, kilometres and "in my name".
    /// </summary>
    private async Task<Error?> CheckUserDataAsync(CreateVehicleInput input, RegistrationCardFields cardFields, CancellationToken cancellationToken)
    {
        List<VehicleTypeRule> allowedTypes = rules.FindTypes(cardFields.VehicleClass, cardFields.Service!.Value);
        bool isAllowedType = input.Type is not null && allowedTypes.Any(type => type.Code == input.Type);
        if (!isAllowedType)
        {
            return Error.Validation("vehicle.type_not_allowed", "Elige qué tipo de vehículo es. Tiene que ser uno que corresponda a lo que dice la tarjeta.");
        }

        Modality? modality = input.Modality;
        if (modality is null && cardFields.Service == ServiceType.Private)
        {
            modality = Modality.PersonalUse;
        }

        ModalityRule? modalityRule = modality is null ? null : rules.FindModality(modality.Value);
        bool isAllowedModality = modalityRule is not null
            && modalityRule.Service == cardFields.Service
            && modalityRule.Types.Contains(input.Type!.Value);
        if (!isAllowedModality)
        {
            return Error.Validation("vehicle.modality_not_allowed", "Elige a qué se dedica el vehículo. Tiene que ser una opción que corresponda a su tipo y servicio.");
        }

        bool isValidYear = cardFields.Year >= OldestYear && cardFields.Year <= BogotaClock.Today().Year + 1;
        if (!isValidYear)
        {
            return Error.Validation("vehicle.invalid_year", "El modelo que dice la tarjeta no parece correcto. Toma otra foto.");
        }

        bool isValidKm = input.Km is >= 0 and <= MaxKm;
        if (!isValidKm)
        {
            return Error.Validation("vehicle.invalid_km", "Escribe los kilómetros que marca el tablero hoy.");
        }

        bool hasMunicipality = input.RegistrationMunicipalityId is not null
            && await municipalities.AnyAsync(municipality => municipality.Id == input.RegistrationMunicipalityId, cancellationToken);
        if (!hasMunicipality)
        {
            return Error.Validation("vehicle.municipality_not_found", "Elige la ciudad donde está matriculado el vehículo.");
        }

        if (input.IsInMyName is null)
        {
            return Error.Validation("vehicle.in_my_name_required", "Dinos si el vehículo está a tu nombre.");
        }

        return null;
    }

    /// <summary>
    /// A vehicle "in my name" needs the user's confirmed cédula and the card owner must be that person.
    /// </summary>
    private static Error? CheckOwner(bool? isInMyName, User? user, RegistrationCardReading card)
    {
        if (isInMyName != true)
        {
            return null;
        }

        string userDocument = TextNormalizer.NormalizeDocumentNumber(user?.IdentityDocumentNumber);
        if (userDocument.Length == 0)
        {
            return Error.Validation("vehicle.id_card_required", "Para registrar un vehículo a tu nombre, primero sube tu cédula.");
        }

        string ownerDocument = TextNormalizer.NormalizeDocumentNumber(card.OwnerDocumentNumber);
        if (ownerDocument != userDocument)
        {
            return Error.Validation(
                "vehicle.owner_mismatch",
                "El propietario de la tarjeta no coincide con tu cédula. Si el vehículo está a nombre de otra persona, dilo así y lo registramos igual.");
        }

        return null;
    }

    private async Task<Vehicle> BuildVehicleAsync(
        Guid actorId,
        CreateVehicleInput input,
        RegistrationCardReading card,
        RegistrationCardFields cardFields,
        CancellationToken cancellationToken)
    {
        string brand = cardFields.Brand!;
        string line = cardFields.Line!;
        string normalizedBrand = TextNormalizer.Normalize(brand);
        string normalizedLine = TextNormalizer.Normalize(line);

        Guid? makeId = await makes.Query()
            .Where(make => make.Name.ToUpper() == normalizedBrand)
            .Select(make => (Guid?)make.Id)
            .FirstOrDefaultAsync(cancellationToken);
        Guid? modelId = null;
        if (makeId is not null)
        {
            modelId = await models.Query()
                .Where(model => model.MakeId == makeId && model.Name.ToUpper() == normalizedLine)
                .Select(model => (Guid?)model.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        Vehicle vehicle = new()
        {
            UserId = actorId,
            Plate = cardFields.Plate!,
            Type = input.Type!.Value,
            RuntClass = card.VehicleClass!.Trim(),
            Service = cardFields.Service!.Value,
            Status = VehicleStatus.Active,
            MakeId = makeId,
            ModelId = modelId,
            MakeName = brand,
            LineName = line,
            Year = cardFields.Year!.Value,
            RegistrationMunicipalityId = input.RegistrationMunicipalityId!.Value,
            RegistrationDate = cardFields.RegistrationDate ?? input.RegistrationDate,
            Fuel = cardFields.Fuel ?? input.Fuel ?? FuelType.Gasoline,
            DisplacementCc = cardFields.DisplacementCc ?? input.DisplacementCc,
            Color = cardFields.Color ?? Clean(input.Color),
            BodyType = cardFields.BodyType ?? Clean(input.BodyType),
            Capacity = cardFields.Capacity ?? input.Capacity,
            Axles = input.Axles,
            Vin = cardFields.Vin ?? Clean(input.Vin),
            EngineNumber = cardFields.EngineNumber ?? Clean(input.EngineNumber),
            ChassisNumber = cardFields.ChassisNumber ?? Clean(input.ChassisNumber),
            SerialNumber = cardFields.SerialNumber ?? Clean(input.SerialNumber),
            TransitLicenceNumber = cardFields.TransitLicenceNumber ?? Clean(input.TransitLicenceNumber),
            TransitAuthority = cardFields.TransitAuthority ?? Clean(input.TransitAuthority),
            IsInUserName = input.IsInMyName,
            OwnerName = Clean(card.OwnerName),
            OwnerDocumentNumber = Clean(card.OwnerDocumentNumber),
            PurchaseDate = input.PurchaseDate,
            PurchasePrice = input.PurchasePrice,
            TaxAppraisal = input.TaxAppraisal
        };

        return vehicle;
    }

    private VehicleModality BuildModality(Vehicle vehicle, CreateVehicleInput input, RegistrationCardFields cardFields, DateOnly today)
    {
        Modality modality = input.Modality ?? Modality.PersonalUse;
        ModalityRule modalityRule = rules.FindModality(modality)!;
        ModalityDetails sent = input.ModalityDetails ?? new ModalityDetails();

        ModalityDetails details = new()
        {
            Platforms = Allowed(modalityRule, "platforms") ? sent.Platforms : [],
            Company = Allowed(modalityRule, "company") ? Clean(sent.Company) : null,
            InternalNumber = Allowed(modalityRule, "internalNumber") ? Clean(sent.InternalNumber) : null,
            OperationCardNumber = Allowed(modalityRule, "operationCardNumber") ? Clean(sent.OperationCardNumber) : null,
            Route = Allowed(modalityRule, "route") ? Clean(sent.Route) : null,
            Clients = Allowed(modalityRule, "clients") ? sent.Clients : []
        };

        VehicleModality vehicleModality = new()
        {
            Vehicle = vehicle,
            Modality = modality,
            Details = details,
            ValidFrom = today
        };

        return vehicleModality;
    }

    private static bool Allowed(ModalityRule modalityRule, string extraData)
    {
        bool isAllowed = modalityRule.ExtraData.Contains(extraData);

        return isAllowed;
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

    private static Result<VehicleCreatedOutput> Fail(Error error)
    {
        return Result<VehicleCreatedOutput>.Failure(error);
    }
}
