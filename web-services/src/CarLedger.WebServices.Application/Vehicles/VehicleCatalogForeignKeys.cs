using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>Shared catalog FK checks for create/update vehicle.</summary>
internal static class VehicleCatalogForeignKeys
{
    public readonly record struct KeySet(
        Guid? MakeId,
        Guid? ModelId,
        Guid? TrimId,
        Guid VehicleClassId,
        Guid ServiceTypeId,
        Guid? RegistrationCityId);

    public static async Task<Message?> ValidateAsync(
        KeySet keys,
        IReadOnlyRepository<VehicleMake> makeReadRepository,
        IReadOnlyRepository<VehicleModel> modelReadRepository,
        IReadOnlyRepository<VehicleTrim> trimReadRepository,
        IReadOnlyRepository<VehicleClass> classReadRepository,
        IReadOnlyRepository<VehicleServiceType> serviceTypeReadRepository,
        IReadOnlyRepository<City> cityReadRepository,
        CancellationToken cancellationToken)
    {
        // Custom make/model (free text) skips the catalog checks for make and model.
        if (keys.MakeId is not null && keys.ModelId is not null)
        {
            var make = await makeReadRepository.GetByIdAsync(keys.MakeId.Value, cancellationToken);
            if (make is null)
            {
                return new Message("MAKE_NOT_FOUND", "Make was not found.");
            }

            var model = await modelReadRepository.GetByIdAsync(keys.ModelId.Value, cancellationToken);
            if (model is null)
            {
                return new Message("MODEL_NOT_FOUND", "Model was not found.");
            }

            if (model.MakeId != keys.MakeId)
            {
                return new Message(
                    "MODEL_MAKE_MISMATCH",
                    "Model does not belong to the selected make.");
            }
        }

        if (keys.TrimId is not null)
        {
            var trim = await trimReadRepository.GetByIdAsync(keys.TrimId.Value, cancellationToken);
            if (trim is null)
            {
                return new Message("TRIM_NOT_FOUND", "Trim was not found.");
            }

            if (keys.ModelId is not null && trim.ModelId != keys.ModelId)
            {
                return new Message(
                    "TRIM_MODEL_MISMATCH",
                    "Trim does not belong to the selected model.");
            }
        }

        var vehicleClass = await classReadRepository.GetByIdAsync(
            keys.VehicleClassId,
            cancellationToken);
        if (vehicleClass is null)
        {
            return new Message("VEHICLE_CLASS_NOT_FOUND", "Vehicle class was not found.");
        }

        var serviceType = await serviceTypeReadRepository.GetByIdAsync(
            keys.ServiceTypeId,
            cancellationToken);
        if (serviceType is null)
        {
            return new Message("SERVICE_TYPE_NOT_FOUND", "Service type was not found.");
        }

        if (keys.RegistrationCityId is not null)
        {
            var city = await cityReadRepository.GetByIdAsync(
                keys.RegistrationCityId.Value,
                cancellationToken);
            if (city is null)
            {
                return new Message("CITY_NOT_FOUND", "Registration city was not found.");
            }
        }

        return null;
    }
}
