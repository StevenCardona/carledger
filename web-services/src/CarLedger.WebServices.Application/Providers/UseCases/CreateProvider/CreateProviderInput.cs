namespace CarLedger.WebServices.Application.Providers.UseCases.CreateProvider;

public sealed class CreateProviderInput
{
    public string ClerkUserId { get; set; } = string.Empty;

    public required string Type { get; set; }

    public required string Name { get; set; }

    public Guid? CityId { get; set; }
}
