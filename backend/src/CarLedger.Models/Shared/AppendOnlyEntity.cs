namespace CarLedger.Models.Shared;

/// <summary>
/// Entity that is only ever added: odometer readings and fixed-quota entries. A correction is another row,
/// so there is no update timestamp and no soft delete (KB §12).
/// </summary>
public abstract class AppendOnlyEntity : Entity
{
    public DateTimeOffset CreatedAt { get; set; }
}
