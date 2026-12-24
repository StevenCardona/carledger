using System.Globalization;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.People;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.People;

namespace CarLedger.Application.Movements.UseCases.GetPersonQuotaSummary;

/// <summary>
/// The quota figures of a person for a month (<c>yyyy-MM</c>, this month when empty), from the quotas they pay.
/// </summary>
public class GetPersonQuotaSummaryUseCase(
    IReadOnlyRepository<Person> people,
    FixedQuotaReader quotaReader)
{
    public async Task<Result<PersonQuotaSummaryOutput>> ExecuteAsync(
        Guid actorId,
        Guid personId,
        string? month,
        CancellationToken cancellationToken)
    {
        bool isOwnPerson = await people.AnyAsync(
            person => person.Id == personId && person.UserId == actorId,
            cancellationToken);
        if (!isOwnPerson)
        {
            return Result<PersonQuotaSummaryOutput>.Failure(PersonErrors.NotFound());
        }

        DateOnly today = BogotaClock.Today();
        DateOnly monthStart = new(today.Year, today.Month, 1);
        if (month is not null)
        {
            bool isValidMonth = DateOnly.TryParseExact(
                month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out monthStart);
            if (!isValidMonth)
            {
                Error invalidMonth = Error.Validation("person.invalid_month", "Revisa el mes. Ejemplo: 2026-12.", new { field = "month" });

                return Result<PersonQuotaSummaryOutput>.Failure(invalidMonth);
            }
        }

        DateOnly monthEnd = monthStart.AddMonths(1).AddDays(-1);
        DateOnly yearStart = new(monthStart.Year, 1, 1);
        List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
            actorId,
            query => query.Where(quota => quota.PersonId == personId && quota.Direction == QuotaDirection.Incoming),
            cancellationToken);

        List<QuotaPeriod> monthPeriods = quotas
            .SelectMany(quota => quota.Standing.Periods)
            .Where(period => period.Number is not null && period.DueDate >= monthStart && period.DueDate <= monthEnd)
            .ToList();
        decimal delivered = quotas.Sum(quota => quota.Standing.PaidBetween(monthStart, monthEnd));
        decimal deliveredThisYear = quotas.Sum(quota => quota.Standing.PaidBetween(yearStart, monthEnd));
        int quotasMet = monthPeriods.Count(period => period.State == QuotaPeriodState.Paid);
        decimal owes = quotas.Sum(quota => quota.Standing.Balance);
        List<DateOnly> owedDates = quotas.SelectMany(quota => quota.Standing.OwedDates).Order().ToList();
        List<FixedQuotaOutput> quotaOutputs = quotas.Select(FixedQuotaReader.ToOutput).ToList();

        PersonQuotaSummaryOutput output = new(
            personId,
            monthStart.Year,
            monthStart.Month,
            delivered,
            monthPeriods.Count,
            quotasMet,
            owes,
            owedDates,
            deliveredThisYear,
            quotaOutputs);

        return Result<PersonQuotaSummaryOutput>.Success(output);
    }
}
