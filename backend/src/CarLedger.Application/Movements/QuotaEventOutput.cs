using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// An entry of a quota as the period history shows it.
/// </summary>
public record QuotaEventOutput(Guid Id, DateOnly Date, QuotaEntryType Type, decimal? Amount, string? Note);
