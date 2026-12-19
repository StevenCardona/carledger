using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Exceptions;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicle;

public sealed class UpdateVehicleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<VehicleActivity> activityReadRepository,
    IRepository<VehicleFieldChange> fieldChangeRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleServiceType> serviceTypeReadRepository,
    IReadOnlyRepository<City> cityReadRepository,
    IReadOnlyRepository<Attachment> attachmentReadRepository,
    IObjectStorage objectStorage,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IUnitOfWork unitOfWork,
    IValidator<UpdateVehicleInput> validator) : IUpdateVehicleUseCase
{
    public async Task<Result<UpdateVehicleOutput>> ExecuteAsync(
        UpdateVehicleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateVehicleOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<UpdateVehicleOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        var vehicle = await vehicleRepository.GetByIdAsync(input.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            return NotFound();
        }

        var fkError = await VehicleCatalogForeignKeys.ValidateAsync(
            new VehicleCatalogForeignKeys.KeySet(
                input.MakeId,
                input.ModelId,
                input.TrimId,
                input.VehicleClassId,
                input.ServiceTypeId,
                input.RegistrationCityId),
            makeReadRepository,
            modelReadRepository,
            trimReadRepository,
            classReadRepository,
            serviceTypeReadRepository,
            cityReadRepository,
            cancellationToken);
        if (fkError is not null)
        {
            return Result<UpdateVehicleOutput>.Failure(ResultStatus.ValidationError, fkError);
        }

        var plate = VehiclePlate.Normalize(input.Plate);
        if (!string.Equals(plate, vehicle.Plate, StringComparison.Ordinal))
        {
            var plateTaken = await vehicleRepository.AnyAsync(
                other =>
                    other.Id != vehicle.Id
                    && other.Plate == plate
                    && other.Status == VehicleStatuses.Active,
                cancellationToken);
            if (plateTaken)
            {
                return Result<UpdateVehicleOutput>.Failure(
                    ResultStatus.Conflict,
                    new Message("PLATE_ALREADY_EXISTS", "An active vehicle already uses this plate."));
            }
        }

        var makeId = input.MakeId;
        var modelId = input.ModelId;
        if (input.TrimId is not null)
        {
            var trim = await trimReadRepository.GetByIdAsync(input.TrimId.Value, cancellationToken);
            var trimModel = trim is null
                ? null
                : await modelReadRepository.GetByIdAsync(trim.ModelId, cancellationToken);
            if (trim is not null && trimModel is not null)
            {
                modelId = trim.ModelId;
                makeId = trimModel.MakeId;
            }
        }

        var fuelType = string.IsNullOrWhiteSpace(input.FuelType) ? vehicle.FuelType : input.FuelType.Trim();
        var customMake = makeId is null ? NormalizeOptional(input.CustomMake) : null;
        var customModel = modelId is null ? NormalizeOptional(input.CustomModel) : null;
        var changedAt = DateTimeOffset.UtcNow;
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "trim_id", FormatGuid(vehicle.TrimId), FormatGuid(input.TrimId), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "make_id", FormatGuid(vehicle.MakeId), FormatGuid(makeId), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "model_id", FormatGuid(vehicle.ModelId), FormatGuid(modelId), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "custom_make", vehicle.CustomMake, customMake, changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "custom_model", vehicle.CustomModel, customModel, changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "vehicle_class_id", vehicle.VehicleClassId.ToString(), input.VehicleClassId.ToString(), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "service_type_id", vehicle.ServiceTypeId.ToString(), input.ServiceTypeId.ToString(), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "plate", vehicle.Plate, plate, changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "vin", vehicle.Vin, NormalizeOptional(input.Vin), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "engine_number", vehicle.EngineNumber, NormalizeOptional(input.EngineNumber), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "chassis_number", vehicle.ChassisNumber, NormalizeOptional(input.ChassisNumber), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "model_year", vehicle.ModelYear.ToString(), input.ModelYear.ToString(), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "color", vehicle.Color, NormalizeOptional(input.Color), changedAt);
        var engineCc = input.EngineCc ?? input.DisplacementCc;
        var transmission = input.Transmission is null
            ? vehicle.Transmission
            : string.IsNullOrWhiteSpace(input.Transmission)
                ? null
                : VehicleTransmissionTypes.Normalize(input.Transmission);
        var previousOwnersCount = input.PreviousOwnersCount ?? vehicle.PreviousOwnersCount;
        var hasGnv = input.HasGnv ?? vehicle.HasGnv;
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "displacement_cc", FormatInt(vehicle.DisplacementCc), FormatInt(engineCc), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "transmission", vehicle.Transmission, transmission, changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "previous_owners_count", FormatInt(vehicle.PreviousOwnersCount), FormatInt(previousOwnersCount), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "has_gnv", vehicle.HasGnv.ToString().ToLowerInvariant(), hasGnv.ToString().ToLowerInvariant(), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "fuel_type", vehicle.FuelType, fuelType, changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "capacity", FormatDecimal(vehicle.Capacity), FormatDecimal(input.Capacity), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "registration_city_id", FormatGuid(vehicle.RegistrationCityId), FormatGuid(input.RegistrationCityId), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "registration_date", FormatDate(vehicle.RegistrationDate), FormatDate(input.RegistrationDate), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "current_odometer", vehicle.CurrentOdometer.ToString(), input.CurrentOdometer.ToString(), changedAt);
        TrackChange(fieldChangeRepository, vehicle.Id, profile.Data.Id, "purchase_date", FormatDate(vehicle.PurchaseDate), FormatDate(input.PurchaseDate), changedAt);

        var newPriceAmount = input.PurchasePriceAmount;
        var newPriceCurrency = string.IsNullOrWhiteSpace(input.PurchasePriceCurrency)
            ? Money.DefaultCurrency
            : input.PurchasePriceCurrency.Trim().ToUpperInvariant();
        TrackChange(
            fieldChangeRepository,
            vehicle.Id,
            profile.Data.Id,
            "purchase_price_amount",
            FormatDecimal(vehicle.PurchasePrice?.Amount),
            FormatDecimal(newPriceAmount),
            changedAt);
        TrackChange(
            fieldChangeRepository,
            vehicle.Id,
            profile.Data.Id,
            "purchase_price_currency",
            vehicle.PurchasePrice?.Currency,
            newPriceAmount is null ? null : newPriceCurrency,
            changedAt);

        vehicle.TrimId = input.TrimId;
        vehicle.MakeId = makeId;
        vehicle.ModelId = modelId;
        vehicle.CustomMake = customMake;
        vehicle.CustomModel = customModel;
        vehicle.VehicleClassId = input.VehicleClassId;
        vehicle.ServiceTypeId = input.ServiceTypeId;
        vehicle.Plate = plate;
        vehicle.Vin = NormalizeOptional(input.Vin);
        vehicle.EngineNumber = NormalizeOptional(input.EngineNumber);
        vehicle.ChassisNumber = NormalizeOptional(input.ChassisNumber);
        vehicle.ModelYear = input.ModelYear;
        vehicle.Color = NormalizeOptional(input.Color);
        vehicle.DisplacementCc = engineCc;
        vehicle.Transmission = transmission;
        vehicle.PreviousOwnersCount = previousOwnersCount;
        vehicle.HasGnv = hasGnv;
        vehicle.FuelType = fuelType;
        vehicle.Capacity = input.Capacity;
        vehicle.RegistrationCityId = input.RegistrationCityId;
        vehicle.RegistrationDate = input.RegistrationDate;
        vehicle.CurrentOdometer = input.CurrentOdometer;
        vehicle.PurchaseDate = input.PurchaseDate;
        vehicle.PurchasePrice = newPriceAmount is null
            ? null
            : new Money(newPriceAmount.Value, newPriceCurrency);

        vehicleRepository.Update(vehicle);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (ExceptionClassification.IsUniqueViolation(ex))
        {
            return Result<UpdateVehicleOutput>.Failure(
                ResultStatus.Conflict,
                new Message("PLATE_ALREADY_EXISTS", "An active vehicle already uses this plate."));
        }

        var activities = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == vehicle.Id && activity.EndedOn == null,
            cancellationToken);
        var names = await VehicleNaming.ResolveAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicle.TrimId,
            vehicle.MakeId,
            vehicle.ModelId,
            cancellationToken,
            vehicle.CustomMake,
            vehicle.CustomModel);

        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var periodSummary = await summaryCalculator.CalculateAsync(
            vehicle.Id,
            from,
            to,
            cancellationToken);
        var photoUrl = await VehiclePhotoResolver.ResolveUrlAsync(
            attachmentReadRepository,
            objectStorage,
            vehicle.Id,
            cancellationToken);

        return Result<UpdateVehicleOutput>.Success(new UpdateVehicleOutput
        {
            Vehicle = VehicleMapper.ToDetailItem(
                vehicle,
                names,
                activities.FirstOrDefault(),
                ownership,
                MonthSummaryItem.FromPeriodSummary(periodSummary),
                photoUrl)
        });
    }

    private static void TrackChange(
        IRepository<VehicleFieldChange> fieldChangeRepository,
        Guid vehicleId,
        Guid userId,
        string fieldName,
        string? oldValue,
        string? newValue,
        DateTimeOffset changedAt)
    {
        if (string.Equals(oldValue, newValue, StringComparison.Ordinal))
        {
            return;
        }

        fieldChangeRepository.Add(new VehicleFieldChange
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            UserId = userId,
            FieldName = fieldName,
            OldValue = oldValue,
            NewValue = newValue,
            ChangedAt = changedAt
        });
    }

    private static Result<UpdateVehicleOutput> NotFound() =>
        Result<UpdateVehicleOutput>.Failure(
            ResultStatus.NotFound,
            new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? FormatGuid(Guid? value) => value?.ToString();

    private static string? FormatInt(int? value) => value?.ToString();

    private static string? FormatDecimal(decimal? value) => value?.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string? FormatDate(DateOnly? value) => value?.ToString("yyyy-MM-dd");
}
