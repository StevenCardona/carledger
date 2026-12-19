namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Race-safe domain user ensure/lookup including soft-deleted rows (F1-04, F1-05).
/// </summary>
public interface IDomainUserStore
{
    /// <summary>
    /// Finds by Clerk subject, including soft-deleted rows (bypasses the global filter).
    /// </summary>
    Task<User?> FindByClerkUserIdIncludingDeletedAsync(
        string clerkUserId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Ensures a domain user for the Clerk subject: reactivate soft-deleted, or insert with
    /// <c>ON CONFLICT (clerk_user_id) DO NOTHING</c> then select (F1-04 / F1-05).
    /// </summary>
    Task<User> EnsureAsync(
        string clerkUserId,
        string? email,
        string? displayName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates email/display name for an existing active user (webhook <c>user.updated</c>).
    /// No-op when the user does not exist.
    /// </summary>
    Task<User?> SyncProfileAsync(
        string clerkUserId,
        string? email,
        string? displayName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes the user, ends ownerships, revokes memberships, and marks sole-owned
    /// vehicles inactive (webhook <c>user.deleted</c>). Idempotent.
    /// </summary>
    Task SoftDeleteByClerkUserIdAsync(
        string clerkUserId,
        CancellationToken cancellationToken = default);
}
