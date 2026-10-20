namespace CarLedger.WebServices.Domain.Entities.Common;

/// <summary>
/// Base type for all persisted domain entities with a Guid primary key.
/// </summary>
public abstract class Entity
{
    /// <summary>Unique identifier. Assigned on create or by seed.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();
}
