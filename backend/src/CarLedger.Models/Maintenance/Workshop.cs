using CarLedger.Models.Profile;
using CarLedger.Models.Shared;

namespace CarLedger.Models.Maintenance;

/// <summary>
/// A workshop or place of the account (KB §8.3). <see cref="NormalizedName"/> has no accents or capitals, so
/// "taller perez" and "Taller Pérez" are the same one.
/// </summary>
public class Workshop : AuditableEntity
{
    public Guid UserId { get; set; }

    public User? User { get; set; }

    public string Name { get; set; } = string.Empty;

    public string NormalizedName { get; set; } = string.Empty;

    public string? City { get; set; }
}
