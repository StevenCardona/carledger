using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Domain.Entities.Providers;

/// <summary>Normalized workshop / station / insurer (design B-03).</summary>
public sealed class Provider : AuditableEntity
{
    public string Type { get; set; } = ProviderTypes.Other;

    public string Name { get; set; } = string.Empty;

    /// <summary>Lowercase, no accents, collapsed spaces — uniqueness key with type + city.</summary>
    public string NormalizedName { get; set; } = string.Empty;

    public Guid? CityId { get; set; }

    public City? City { get; set; }

    public string Status { get; set; } = ProviderStatuses.Active;

    public Guid? MergedIntoId { get; set; }

    public Provider? MergedInto { get; set; }

    public Guid CreatedByUserId { get; set; }
}
