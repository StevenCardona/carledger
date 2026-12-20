using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.People;

/// <summary>
/// A driver, helper or client of the account (KB §9). Never deleted. Each account has one fixed generic person,
/// "Cliente ocasional" (<see cref="IsGenericClient"/>), for one-off renters.
/// </summary>
public class Person : AuditableEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public string FullName { get; set; } = string.Empty;

    public IdentityDocumentType? DocumentType { get; set; }

    /// <summary>
    /// Encrypted in the database; never searched.
    /// </summary>
    public string? DocumentNumber { get; set; }

    /// <summary>
    /// Blind index of the document number (keyed hash), only to keep it unique per account without decrypting.
    /// </summary>
    public string? DocumentNumberHash { get; set; }

    public string? Phone { get; set; }

    public PersonRole Role { get; set; } = PersonRole.Driver;

    /// <summary>
    /// Encrypted in the database.
    /// </summary>
    public string? LicenceNumber { get; set; }

    public List<LicenceCategory> LicenceCategories { get; set; } = [];

    public string? Note { get; set; }

    public PersonStatus Status { get; set; } = PersonStatus.Active;

    public bool IsGenericClient { get; set; }
}
