using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.AddQuotaEntry;

/// <summary>
/// An exception of a fixed quota (KB §7.3). Date defaults to today. ToDate (not paid, not applicable) covers every
/// due date from Date to ToDate. Amount: what was paid (partial), the payment of debt, or the write-off (all the
/// balance when empty).
/// </summary>
public record AddQuotaEntryInput(QuotaEntryType? Type, DateOnly? Date, DateOnly? ToDate, decimal? Amount, string? Note);
