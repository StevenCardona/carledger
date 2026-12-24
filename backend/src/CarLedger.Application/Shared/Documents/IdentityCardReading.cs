namespace CarLedger.Application.Shared.Documents;

/// <summary>
/// What the AI reads from a cédula de ciudadanía, front and back (KB §5.4). Text exactly as printed, or null.
/// </summary>
public sealed class IdentityCardReading
{
    public string? DocumentNumber { get; set; }

    public string? LastNames { get; set; }

    public string? FirstNames { get; set; }

    public string? BirthDate { get; set; }
}
