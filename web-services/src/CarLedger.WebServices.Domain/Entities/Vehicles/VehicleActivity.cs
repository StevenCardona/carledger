namespace CarLedger.WebServices.Domain.Entities.Vehicles;

/// <summary>
/// Usage activity over time (personal, taxi, platform, etc.).
/// </summary>
public sealed class VehicleActivity : AuditableEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    /// <summary>
    /// personal, taxi, platform, contract, cargo, other.
    /// </summary>
    public string ActivityType { get; set; } = string.Empty;

    public string? PlatformOrClient { get; set; }

    public DateOnly StartedOn { get; set; }

    public DateOnly? EndedOn { get; set; }
}

