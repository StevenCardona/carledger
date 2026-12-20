using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Legal;

/// <summary>
/// A registration card, cédula or driving licence with its pictures. A new upload leaves the previous one as
/// history: <see cref="IsCurrent"/> marks the latest (KB §5.5). Files, read fields and differences are encrypted.
/// </summary>
public class Document : AuditableEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public DocumentOwnerType OwnerType { get; set; }

    public Guid OwnerId { get; set; }

    public DocumentType Type { get; set; }

    public string FrontFileKey { get; set; } = string.Empty;

    public string? BackFileKey { get; set; }

    /// <summary>
    /// What the AI read, as JSON; encrypted in the database.
    /// </summary>
    public string? ReadFieldsJson { get; set; }

    /// <summary>
    /// Differences found against what the user typed, as JSON; encrypted in the database.
    /// </summary>
    public string? DifferencesJson { get; set; }

    public DateTimeOffset UploadedAt { get; set; }

    /// <summary>
    /// When the user checked the read fields and accepted them. A document without it is only a reading waiting
    /// for confirmation: it is never current and never shown as history.
    /// </summary>
    public DateTimeOffset? ConfirmedAt { get; set; }

    public bool IsCurrent { get; set; }
}
