namespace CarLedger.WebServices.Application.Providers.UseCases.ListProviders;

public sealed class ListProvidersInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public string? Type { get; set; }

    public string? Q { get; set; }

    public Guid? CityId { get; set; }
}
