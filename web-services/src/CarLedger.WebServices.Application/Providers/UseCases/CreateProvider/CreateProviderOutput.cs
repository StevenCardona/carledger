using CarLedger.WebServices.Application.Providers.Models;

namespace CarLedger.WebServices.Application.Providers.UseCases.CreateProvider;

public sealed class CreateProviderOutput
{
    public required ProviderItem Provider { get; init; }
}
