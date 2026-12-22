using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;

namespace CarLedger.Application.Movements.UseCases.GetFixedQuotaPeriods;

/// <summary>
/// The period-by-period history of a quota ("Entregas"), newest first. Without dates: the last 90 days.
/// </summary>
public class GetFixedQuotaPeriodsUseCase(FixedQuotaReader quotaReader)
{
    public const int DefaultDays = 90;

    public async Task<Result<FixedQuotaPeriodsOutput>> ExecuteAsync(
        Guid actorId,
        Guid quotaId,
        DateOnly? from,
        DateOnly? to,
        CancellationToken cancellationToken)
    {
        FixedQuotaWithStanding? current = await quotaReader.ReadOneAsync(actorId, quotaId, cancellationToken);
        if (current is null)
        {
            return Result<FixedQuotaPeriodsOutput>.Failure(QuotaErrors.NotFound());
        }

        DateOnly lastDay = to ?? BogotaClock.Today();
        DateOnly firstDay = from ?? lastDay.AddDays(1 - DefaultDays);
        if (firstDay > lastDay)
        {
            return Result<FixedQuotaPeriodsOutput>.Failure(QuotaErrors.InvalidDate());
        }

        List<QuotaPeriod> periods = current.Standing.Periods
            .Where(period => period.DueDate >= firstDay && period.DueDate <= lastDay)
            .OrderByDescending(period => period.DueDate)
            .ToList();
        List<QuotaEventOutput> events = current.Events
            .Where(item => item.Date >= firstDay && item.Date <= lastDay)
            .OrderByDescending(item => item.Date)
            .ThenByDescending(item => item.CreatedAt)
            .Select(item => new QuotaEventOutput(item.Id, item.Date, item.Type, item.Amount, item.Note))
            .ToList();

        FixedQuotaPeriodsOutput output = new(FixedQuotaReader.ToOutput(current), firstDay, lastDay, periods, events);

        return Result<FixedQuotaPeriodsOutput>.Success(output);
    }
}
