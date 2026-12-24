namespace CarLedger.Application.Profile;

/// <summary>
/// Marks on <c>User.ClerkUserId</c> once the account is deleted: the Clerk id is freed at once, so signing in again
/// starts a new, empty account, and the anonymisation job knows which accounts are still waiting.
/// </summary>
public static class DeletedAccount
{
    public const string DeletedPrefix = "deleted:";
    public const string AnonymizedPrefix = "anonymized:";
    public const string AnonymizedPersonName = "Persona eliminada";
}
