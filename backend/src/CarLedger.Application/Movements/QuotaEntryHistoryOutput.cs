using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// A quota exception as the vehicle's history lists it. Amount: what was not paid, the partial payment, the payment
/// of debt or the write-off; none for "not applicable".
/// </summary>
public record QuotaEntryHistoryOutput(
    Guid Id,
    Guid FixedQuotaId,
    QuotaDirection Direction,
    QuotaEntryType Type,
    DateOnly Date,
    decimal? Amount,
    string? Note,
    string? PersonName,
    string? CounterpartyName);
