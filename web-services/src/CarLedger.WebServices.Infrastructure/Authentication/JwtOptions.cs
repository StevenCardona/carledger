namespace CarLedger.WebServices.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Authority { get; set; } = string.Empty;

    public string[] AuthorizedParties { get; set; } = [];
}
