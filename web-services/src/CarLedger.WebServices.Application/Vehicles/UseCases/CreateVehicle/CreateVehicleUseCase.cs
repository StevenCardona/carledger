using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public sealed class CreateVehicleUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Vehicle> vehicleRepository,
    IRepository<VehicleOwnership> ownershipRepository,
    IRepository<VehicleActivity> activityRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleServiceType> serviceTypeReadRepository,
    IReadOnlyRepository<City> cityReadRepository,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IUnitOfWork unitOfWork,
    IValidator<CreateVehicleInput> validator) : ICreateVehicleUseCase
{
    public async Task<Result<CreateVehicleOutput>> ExecuteAsync(
        CreateVehicleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateVehicleOutput>.Failure(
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
            return Result<CreateVehicleOutput>.Failure(profile.Status, profile.Messages);
        }

        var fkError = await ValidateForeignKeysAsync(input, cancellationToken);
        if (fkError is not null)
        {
            return Result<CreateVehicleOutput>.Failure(ResultStatus.ValidationError, fkError);
        }

        var plate = VehiclePlate.Normalize(input.Plate);
        var plateTaken = await vehicleRepository.AnyAsync(
            vehicle => vehicle.Plate == plate && vehicle.Status == VehicleStatuses.Active,
            cancellationToken);
        if (plateTaken)
        {
            return Result<CreateVehicleOutput>.Failure(
                ResultStatus.Conflict,
                new Message("PLATE_ALREADY_EXISTS", "An active vehicle already uses this plate."));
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

        var vehicleId = Guid.NewGuid();
        var today = ColombiaCalendar.Today();
        var vehicle = new Vehicle
        {
            Id = vehicleId,
            TrimId = input.TrimId,
            MakeId = makeId,
            ModelId = modelId,
            VehicleClassId = input.VehicleClassId,
            ServiceTypeId = input.ServiceTypeId,
            Plate = plate,
            Vin = NormalizeOptional(input.Vin),
            EngineNumber = NormalizeOptional(input.EngineNumber),
            ChassisNumber = NormalizeOptional(input.ChassisNumber),
            ModelYear = input.ModelYear,
            Color = NormalizeOptional(input.Color),
            DisplacementCc = input.DisplacementCc,
            FuelType = input.FuelType.Trim(),
            Capacity = input.Capacity,
            RegistrationCityId = input.RegistrationCityId,
            RegistrationDate = input.RegistrationDate,
            CurrentOdometer = input.CurrentOdometer,
            PurchaseDate = input.PurchaseDate,
            PurchasePrice = input.PurchasePriceAmount is null
                ? null
                : new Money(
                    input.PurchasePriceAmount.Value,
                    string.IsNullOrWhiteSpace(input.PurchasePriceCurrency)
                        ? Money.DefaultCurrency
                        : input.PurchasePriceCurrency),
            Status = VehicleStatuses.Active,
            VerificationStatus = VerificationStatuses.Unverified
        };

        var ownership = new VehicleOwnership
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            UserId = profile.Data!.Id,
            StartedOn = today,
            EndedOn = null
        };

        var activity = new VehicleActivity
        {
            Id = Guid.NewGuid(),
            VehicleId = vehicleId,
            ActivityType = VehicleActivityTypes.Normalize(input.Activity.ActivityType),
            PlatformOrClient = NormalizeOptional(input.Activity.PlatformOrClient),
            StartedOn = input.Activity.StartedOn,
            EndedOn = null
        };

        vehicleRepository.Add(vehicle);
        ownershipRepository.Add(ownership);
        activityRepository.Add(activity);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (IsUniqueViolation(ex))
        {
            return Result<CreateVehicleOutput>.Failure(
                ResultStatus.Conflict,
                new Message("PLATE_ALREADY_EXISTS", "An active vehicle already uses this plate."));
        }

        var names = await VehicleNaming.ResolveAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicle.TrimId,
            vehicle.MakeId,
            vehicle.ModelId,
            cancellationToken);

        var (from, to) = ColombiaCalendar.CurrentMonthRange();
        var periodSummary = await summaryCalculator.CalculateAsync(
            vehicle.Id,
            from,
            to,
            cancellationToken);

        return Result<CreateVehicleOutput>.Success(new CreateVehicleOutput
        {
            Vehicle = VehicleMapper.ToDetailItem(
                vehicle,
                names,
                activity,
                ownership,
                MonthSummaryItem.FromPeriodSummary(periodSummary),
                photoUrl: null)
        });
    }

    private async Task<Message?> ValidateForeignKeysAsync(
        CreateVehicleInput input,
        CancellationToken cancellationToken)
    {
        var make = await makeReadRepository.GetByIdAsync(input.MakeId, cancellationToken);
        if (make is null)
        {
            return new Message("MAKE_NOT_FOUND", "Make was not found.");
        }

        var model = await modelReadRepository.GetByIdAsync(input.ModelId, cancellationToken);
        if (model is null)
        {
            return new Message("MODEL_NOT_FOUND", "Model was not found.");
        }

        if (model.MakeId != input.MakeId)
        {
            return new Message(
                "MODEL_MAKE_MISMATCH",
                "Model does not belong to the selected make.");
        }

        if (input.TrimId is not null)
        {
            var trim = await trimReadRepository.GetByIdAsync(input.TrimId.Value, cancellationToken);
            if (trim is null)
            {
                return new Message("TRIM_NOT_FOUND", "Trim was not found.");
            }

            if (trim.ModelId != input.ModelId)
            {
                return new Message(
                    "TRIM_MODEL_MISMATCH",
                    "Trim does not belong to the selected model.");
            }
        }

        var vehicleClass = await classReadRepository.GetByIdAsync(
            input.VehicleClassId,
            cancellationToken);
        if (vehicleClass is null)
        {
            return new Message("VEHICLE_CLASS_NOT_FOUND", "Vehicle class was not found.");
        }

        var serviceType = await serviceTypeReadRepository.GetByIdAsync(
            input.ServiceTypeId,
            cancellationToken);
        if (serviceType is null)
        {
            return new Message("SERVICE_TYPE_NOT_FOUND", "Service type was not found.");
        }

        if (input.RegistrationCityId is not null)
        {
            var city = await cityReadRepository.GetByIdAsync(
                input.RegistrationCityId.Value,
                cancellationToken);
            if (city is null)
            {
                return new Message("CITY_NOT_FOUND", "Registration city was not found.");
            }
        }

        return null;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsUniqueViolation(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var message = current.Message;
            if (message.Contains("23505", StringComparison.Ordinal)
                || message.Contains("unique", StringComparison.OrdinalIgnoreCase)
                || message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
