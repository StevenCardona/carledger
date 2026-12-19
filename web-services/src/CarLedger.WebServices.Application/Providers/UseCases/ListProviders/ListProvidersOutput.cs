using CarLedger.WebServices.Application.Providers.Models;

namespace CarLedger.WebServices.Application.Providers.UseCases.ListProviders;

public sealed class ListProvidersOutput
{
    public required IReadOnlyList<ProviderItem> Items { get; init; }
}
