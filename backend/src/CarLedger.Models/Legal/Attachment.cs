using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Legal;

/// <summary>
/// A receipt or invoice picture attached to a fuel log, expense or maintenance record. The file is encrypted.
/// </summary>
public class Attachment : AuditableEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public AttachmentOwnerType OwnerType { get; set; }

    public Guid OwnerId { get; set; }

    public string FileKey { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public AttachmentKind Kind { get; set; }
}
