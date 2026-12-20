using CarLedger.Models.Shared;

namespace CarLedger.Models.Profile;

/// <summary>
/// The account owner, created on the first request from the Clerk token (KB §2). One account is one user.
/// </summary>
public class User : AuditableEntity
{
    public string ClerkUserId { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public string? Email { get; set; }

    /// <summary>
    /// Days before a due date when it becomes "Por vencer": 5, 10, 15 or 20 (KB §11, D-31).
    /// </summary>
    public int AlertLeadDays { get; set; } = 15;

    public DateTimeOffset? ConsentAcceptedAt { get; set; }

    public string? ConsentVersion { get; set; }

    /// <summary>
    /// Read from the user's cédula; encrypted in the database (KB §5.5).
    /// </summary>
    public string? IdentityDocumentNumber { get; set; }
}
