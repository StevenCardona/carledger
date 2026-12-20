namespace CarLedger.Models.Shared;

/// <summary>
/// Base of every persisted entity: a Guid primary key assigned when the object is created.
/// </summary>
public abstract class Entity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
}
