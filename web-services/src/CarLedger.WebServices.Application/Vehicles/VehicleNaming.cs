using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles;

internal static class VehicleNaming
{
    public static async Task<CatalogNames> ResolveAsync(
        IReadOnlyRepository<VehicleTrim> trimReadRepository,
        IReadOnlyRepository<VehicleModel> modelReadRepository,
        IReadOnlyRepository<VehicleMake> makeReadRepository,
        Guid? trimId,
        Guid? makeId,
        Guid? modelId,
        CancellationToken cancellationToken,
        string? customMake = null,
        string? customModel = null)
    {
        var map = await ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            [
                new NamingKey(Guid.Empty, trimId, makeId, modelId, customMake, customModel)
            ],
            cancellationToken);

        return map.TryGetValue(Guid.Empty, out var names) ? names : CatalogNames.Empty;
    }

    public static async Task<IReadOnlyDictionary<Guid, CatalogNames>> ResolveManyAsync(
        IReadOnlyRepository<VehicleTrim> trimReadRepository,
        IReadOnlyRepository<VehicleModel> modelReadRepository,
        IReadOnlyRepository<VehicleMake> makeReadRepository,
        IReadOnlyList<Vehicle> vehicles,
        CancellationToken cancellationToken)
    {
        var keys = vehicles
            .Select(vehicle => new NamingKey(
                vehicle.Id,
                vehicle.TrimId,
                vehicle.MakeId,
                vehicle.ModelId,
                vehicle.CustomMake,
                vehicle.CustomModel))
            .ToArray();
        return await ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            keys,
            cancellationToken);
    }

    private static async Task<IReadOnlyDictionary<Guid, CatalogNames>> ResolveManyAsync(
        IReadOnlyRepository<VehicleTrim> trimReadRepository,
        IReadOnlyRepository<VehicleModel> modelReadRepository,
        IReadOnlyRepository<VehicleMake> makeReadRepository,
        IReadOnlyList<NamingKey> keys,
        CancellationToken cancellationToken)
    {
        if (keys.Count == 0)
        {
            return new Dictionary<Guid, CatalogNames>();
        }

        var trimIds = keys
            .Where(key => key.TrimId is not null)
            .Select(key => key.TrimId!.Value)
            .ToHashSet();
        var modelIds = keys
            .Where(key => key.ModelId is not null)
            .Select(key => key.ModelId!.Value)
            .ToHashSet();
        var makeIds = keys
            .Where(key => key.MakeId is not null)
            .Select(key => key.MakeId!.Value)
            .ToHashSet();

        var trims = trimIds.Count == 0
            ? Array.Empty<VehicleTrim>()
            : await trimReadRepository.ListAsync(trim => trimIds.Contains(trim.Id), cancellationToken);
        var trimsById = trims.ToDictionary(trim => trim.Id);

        foreach (var trim in trims)
        {
            modelIds.Add(trim.ModelId);
        }

        var models = modelIds.Count == 0
            ? Array.Empty<VehicleModel>()
            : await modelReadRepository.ListAsync(model => modelIds.Contains(model.Id), cancellationToken);
        var modelsById = models.ToDictionary(model => model.Id);

        foreach (var model in models)
        {
            makeIds.Add(model.MakeId);
        }

        var makes = makeIds.Count == 0
            ? Array.Empty<VehicleMake>()
            : await makeReadRepository.ListAsync(make => makeIds.Contains(make.Id), cancellationToken);
        var makesById = makes.ToDictionary(make => make.Id);

        var result = new Dictionary<Guid, CatalogNames>(keys.Count);
        foreach (var key in keys)
        {
            result[key.VehicleId] = ResolveFromMaps(
                key.TrimId,
                key.MakeId,
                key.ModelId,
                key.CustomMake,
                key.CustomModel,
                trimsById,
                modelsById,
                makesById);
        }

        return result;
    }

    private static CatalogNames ResolveFromMaps(
        Guid? trimId,
        Guid? makeId,
        Guid? modelId,
        string? customMake,
        string? customModel,
        IReadOnlyDictionary<Guid, VehicleTrim> trimsById,
        IReadOnlyDictionary<Guid, VehicleModel> modelsById,
        IReadOnlyDictionary<Guid, VehicleMake> makesById)
    {
        if (trimId is not null && trimsById.TryGetValue(trimId.Value, out var trim))
        {
            if (!modelsById.TryGetValue(trim.ModelId, out var trimModel))
            {
                return new CatalogNames(null, null, string.Empty, string.Empty, trim.Name);
            }

            makesById.TryGetValue(trimModel.MakeId, out var trimMake);
            return new CatalogNames(
                trimMake?.Id ?? makeId,
                trimModel.Id,
                trimMake?.Name ?? string.Empty,
                trimModel.Name,
                trim.Name);
        }

        if (modelId is null && makeId is null)
        {
            return string.IsNullOrWhiteSpace(customMake) && string.IsNullOrWhiteSpace(customModel)
                ? CatalogNames.Empty
                : new CatalogNames(null, null, customMake?.Trim() ?? string.Empty, customModel?.Trim() ?? string.Empty, null);
        }

        VehicleModel? model = null;
        if (modelId is not null)
        {
            modelsById.TryGetValue(modelId.Value, out model);
        }

        var resolvedMakeId = makeId ?? model?.MakeId;
        VehicleMake? make = null;
        if (resolvedMakeId is not null)
        {
            makesById.TryGetValue(resolvedMakeId.Value, out make);
        }

        return new CatalogNames(
            make?.Id ?? resolvedMakeId,
            model?.Id ?? modelId,
            make?.Name ?? string.Empty,
            model?.Name ?? string.Empty,
            null);
    }

    public static string BuildDisplayName(CatalogNames names, string plate)
    {
        if (!string.IsNullOrWhiteSpace(names.MakeName) && !string.IsNullOrWhiteSpace(names.ModelName))
        {
            return $"{names.MakeName} {names.ModelName}".Trim();
        }

        return plate;
    }

    public readonly record struct CatalogNames(
        Guid? MakeId,
        Guid? ModelId,
        string MakeName,
        string ModelName,
        string? TrimName)
    {
        public static CatalogNames Empty => new(null, null, string.Empty, string.Empty, null);
    }

    private readonly record struct NamingKey(
        Guid VehicleId,
        Guid? TrimId,
        Guid? MakeId,
        Guid? ModelId,
        string? CustomMake,
        string? CustomModel);
}
