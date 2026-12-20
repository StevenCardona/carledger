namespace CarLedger.Application.Profile;

/// <summary>
/// Settings of the <c>Profile</c> section. The consent text itself lives in the frontend messages; only its version is here.
/// </summary>
public class ProfileSettings
{
    public const string SectionName = "Profile";

    public string ConsentVersion { get; set; } = string.Empty;
}
