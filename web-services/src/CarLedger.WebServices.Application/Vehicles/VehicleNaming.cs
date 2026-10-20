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
        CancellationToken cancellationToken)
    {
        if (trimId is null)
        {
            return CatalogNames.Empty;
        }

        var trim = await trimReadRepository.GetByIdAsync(trimId.Value, cancellationToken);
        if (trim is null)
        {
            return CatalogNames.Empty;
        }

        var model = await modelReadRepository.GetByIdAsync(trim.ModelId, cancellationToken);
        if (model is null)
        {
            return new CatalogNames(null, null, string.Empty, string.Empty, trim.Name);
        }

        var make = await makeReadRepository.GetByIdAsync(model.MakeId, cancellationToken);
        return new CatalogNames(
            make?.Id,
            model.Id,
            make?.Name ?? string.Empty,
            model.Name,
            trim.Name);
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
