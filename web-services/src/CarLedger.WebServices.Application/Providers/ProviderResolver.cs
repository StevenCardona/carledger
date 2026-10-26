using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.Providers;

namespace CarLedger.WebServices.Application.Providers;

/// <summary>Finds or creates a provider from id or free-text name (design B-03).</summary>
internal static class ProviderResolver
{
    public static async Task<Provider?> ResolveAsync(
        IRepository<Provider> providerRepository,
        Guid? providerId,
        string? providerName,
        string type,
        Guid? cityId,
        Guid createdByUserId,
        CancellationToken cancellationToken)
    {
        if (providerId is not null)
        {
            var existing = await providerRepository.GetByIdAsync(providerId.Value, cancellationToken);
            if (existing is not null
                && existing.Status == ProviderStatuses.Active
                && existing.DeletedAt is null)
            {
                return existing;
            }
        }

        if (string.IsNullOrWhiteSpace(providerName))
        {
            return null;
        }

        var name = providerName.Trim();
        var normalized = ProviderNameNormalizer.Normalize(name);
        if (normalized.Length == 0)
        {
            return null;
        }

        var matches = await providerRepository.ListAsync(
            provider =>
                provider.Type == type
                && provider.NormalizedName == normalized
                && provider.CityId == cityId
                && provider.Status == ProviderStatuses.Active,
            cancellationToken);
        var found = matches.FirstOrDefault();
        if (found is not null)
        {
            return found;
        }

        var created = new Provider
        {
            Id = Guid.NewGuid(),
            Type = type,
            Name = name,
            NormalizedName = normalized,
            CityId = cityId,
            Status = ProviderStatuses.Active,
            CreatedByUserId = createdByUserId
        };
        providerRepository.Add(created);
        return created;
    }
}
