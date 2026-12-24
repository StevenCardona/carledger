using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Loads fixed quotas with their entries (two queries) and works out where each one stands.
/// </summary>
public class FixedQuotaReader(
    IReadOnlyRepository<FixedQuota> fixedQuotas,
    IReadOnlyRepository<FixedQuotaEntry> entries)
{
    /// <summary>
    /// The quotas the filter selects, on the user's vehicles only.
    /// </summary>
    public async Task<List<FixedQuotaWithStanding>> ReadAsync(
        Guid actorId,
        Func<IQueryable<FixedQuota>, IQueryable<FixedQuota>> filter,
        CancellationToken cancellationToken)
    {
        IQueryable<FixedQuota> query = fixedQuotas.Query()
            .Include(quota => quota.Vehicle)
            .Include(quota => quota.Person)
            .Include(quota => quota.ExpenseConcept)
            .Where(quota => quota.Vehicle!.UserId == actorId);

        List<FixedQuota> quotas = await filter(query).ToListAsync(cancellationToken);
        List<Guid> quotaIds = quotas.Select(quota => quota.Id).ToList();
        List<FixedQuotaEntry> allEntries = await entries.Query()
            .Where(entry => quotaIds.Contains(entry.FixedQuotaId))
            .ToListAsync(cancellationToken);

        DateOnly today = BogotaClock.Today();
        List<FixedQuotaWithStanding> results = [];
        foreach (FixedQuota quota in quotas)
        {
            List<QuotaEvent> events = allEntries
                .Where(entry => entry.FixedQuotaId == quota.Id)
                .Select(entry => new QuotaEvent(entry.Id, entry.Date, entry.Type, entry.Amount, entry.CreatedAt, entry.Note))
                .ToList();
            QuotaStanding standing = CalculateQuotaStanding.On(PlanOf(quota), events, today);
            results.Add(new FixedQuotaWithStanding(quota, events, standing));
        }

        return results;
    }

    public async Task<FixedQuotaWithStanding?> ReadOneAsync(Guid actorId, Guid quotaId, CancellationToken cancellationToken)
    {
        List<FixedQuotaWithStanding> found = await ReadAsync(
            actorId,
            query => query.Where(quota => quota.Id == quotaId),
            cancellationToken);

        return found.FirstOrDefault();
    }

    public static QuotaPlan PlanOf(FixedQuota quota)
    {
        QuotaPlan plan = new(quota.Frequency, quota.ApplicableDays, quota.StartDate, quota.EndDate, quota.TotalQuotas, quota.Amount);

        return plan;
    }

    public static FixedQuotaOutput ToOutput(FixedQuotaWithStanding item)
    {
        FixedQuota quota = item.Quota;
        QuotaStanding standing = item.Standing;

        // A quota whose end date has passed is ended even if nobody ended it by hand.
        bool isPastItsEnd = quota.EndDate is not null && quota.EndDate < BogotaClock.Today();
        QuotaStatus status = isPastItsEnd ? QuotaStatus.Ended : quota.Status;
        FixedQuotaOutput output = new(
            quota.Id,
            quota.VehicleId,
            quota.Vehicle!.Plate,
            quota.Direction,
            quota.PersonId,
            quota.Person?.FullName,
            quota.CounterpartyName,
            quota.ExpenseConceptId,
            quota.ExpenseConcept?.Name,
            quota.Amount,
            standing.CurrentAmount,
            quota.Frequency,
            quota.ApplicableDays,
            quota.StartDate,
            quota.EndDate,
            quota.TotalQuotas,
            standing.QuotasCounted,
            standing.IsComplete,
            status,
            standing.Balance,
            standing.OwedDates);

        return output;
    }
}
