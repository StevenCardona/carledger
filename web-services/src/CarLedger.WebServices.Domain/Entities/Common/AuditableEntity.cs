namespace CarLedger.WebServices.Domain.Entities.Common;

/// <summary>
/// Entity with create/update timestamps and soft-delete support
/// (<c>created_at</c>, <c>updated_at</c>, <c>deleted_at</c> in schema <c>core</c>).
/// </summary>
public abstract class AuditableEntity : Entity
{
    /// <summary>UTC timestamp when the row was created.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>UTC timestamp of the last update.</summary>
    public DateTimeOffset UpdatedAt { get; set; }

    /// <summary>When set, the row is soft-deleted and hidden by default query filters.</summary>
    public DateTimeOffset? DeletedAt { get; set; }

    /// <summary>True when <see cref="DeletedAt"/> has a value.</summary>
    public bool IsDeleted => DeletedAt.HasValue;
}
