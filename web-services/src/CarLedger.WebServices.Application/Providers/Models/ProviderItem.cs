namespace CarLedger.WebServices.Application.Providers.Models;

public sealed class ProviderItem
{
    public required Guid Id { get; init; }

    public required string Type { get; init; }

    public required string Name { get; init; }

    public Guid? CityId { get; init; }

    public required string Status { get; init; }
}
