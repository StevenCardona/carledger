using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// An entry of a fixed quota, as the rules need it.
/// </summary>
public record QuotaEvent(Guid Id, DateOnly Date, QuotaEntryType Type, decimal? Amount, DateTimeOffset CreatedAt, string? Note = null);
