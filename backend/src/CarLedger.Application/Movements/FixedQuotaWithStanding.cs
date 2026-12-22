using CarLedger.Application.Movements.Rules;
using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements;

/// <summary>
/// A quota loaded with its entries and where it stands today.
/// </summary>
public record FixedQuotaWithStanding(FixedQuota Quota, IReadOnlyList<QuotaEvent> Events, QuotaStanding Standing);
