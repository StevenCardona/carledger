namespace CarLedger.Models.Shared;

/// <summary>
/// Entity with create and update timestamps (UTC) and soft delete: nothing is erased from the history
/// (KB §3, principle 8). A row with <see cref="DeletedAt"/> set is hidden from every query.
/// </summary>
public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
}
