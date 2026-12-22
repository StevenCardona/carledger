namespace CarLedger.Application.Profile;

/// <summary>
/// Settings of the <c>AccountDeletion</c> section: how long a deleted account is kept before it is anonymised and its
/// files are deleted, and how often the job looks for such accounts.
/// </summary>
public class AccountDeletionSettings
{
    public const string SectionName = "AccountDeletion";

    public int RetentionDays { get; set; } = 30;

    public int CheckIntervalHours { get; set; } = 6;
}
