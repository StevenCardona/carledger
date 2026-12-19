namespace CarLedger.WebServices.Infrastructure.Reference;

/// <summary>Load/admin API key for reference rule writes (F1-01).</summary>
public sealed class ReferenceApiKeyOptions
{
    public const string SectionName = "Reference";

    /// <summary>Compared to the <c>X-Api-Key</c> header with a constant-time check.</summary>
    public string? ApiKey { get; set; }
}
