namespace CarLedger.Application.Catalog;

/// <summary>
/// A maintenance type of the catalog (KB §8.1). "Otro" requires a description.
/// </summary>
public record MaintenanceTypeOutput(Guid Id, string Code, string Name, bool RequiresDescription);
