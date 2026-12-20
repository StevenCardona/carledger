using CarLedger.Models.Shared;

namespace CarLedger.Models.Movements;

/// <summary>
/// An exception of a fixed quota on a date: not paid, partly paid, not applicable, a payment of debt or a
/// forgiveness (KB §7.3). Only added: a correction is another entry.
/// </summary>
public class FixedQuotaEntry : AppendOnlyEntity
{
    public Guid FixedQuotaId { get; set; }

    public FixedQuota? FixedQuota { get; set; }

    public DateOnly Date { get; set; }

    public QuotaEntryType Type { get; set; }

    public decimal? Amount { get; set; }

    public string? Note { get; set; }
}
