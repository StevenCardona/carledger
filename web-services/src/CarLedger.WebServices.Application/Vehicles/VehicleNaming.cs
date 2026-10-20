using CarLedger.WebServices.Domain.Entities.Catalog;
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
        CancellationToken cancellationToken)
    {
        if (trimId is not null)
        {
            var trim = await trimReadRepository.GetByIdAsync(trimId.Value, cancellationToken);
            if (trim is not null)
            {
                var trimModel = await modelReadRepository.GetByIdAsync(trim.ModelId, cancellationToken);
                if (trimModel is null)
                {
                    return new CatalogNames(null, null, string.Empty, string.Empty, trim.Name);
                }

                var trimMake = await makeReadRepository.GetByIdAsync(trimModel.MakeId, cancellationToken);
                return new CatalogNames(
                    trimMake?.Id ?? makeId,
                    trimModel.Id,
                    trimMake?.Name ?? string.Empty,
                    trimModel.Name,
                    trim.Name);
            }
        }

        if (modelId is null && makeId is null)
        {
            return CatalogNames.Empty;
        }

        VehicleModel? model = null;
        if (modelId is not null)
        {
            model = await modelReadRepository.GetByIdAsync(modelId.Value, cancellationToken);
        }

        var resolvedMakeId = makeId ?? model?.MakeId;
        VehicleMake? make = null;
        if (resolvedMakeId is not null)
        {
            make = await makeReadRepository.GetByIdAsync(resolvedMakeId.Value, cancellationToken);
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
}
