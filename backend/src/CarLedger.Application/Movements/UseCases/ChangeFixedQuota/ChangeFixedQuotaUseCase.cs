using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements.UseCases.ChangeFixedQuota;

/// <summary>
/// Pauses, resumes, changes the amount from a date or ends a fixed quota (KB §7.3). Each change is kept as an entry,
/// so earlier periods keep what applied to them; an ended quota keeps its debt visible.
/// </summary>
public class ChangeFixedQuotaUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IRepository<FixedQuota> fixedQuotas,
    IRepository<FixedQuotaEntry> entries,
    IUnitOfWork unitOfWork,
    FixedQuotaReader quotaReader)
{
    public async Task<Result<FixedQuotaOutput>> ExecuteAsync(
        Guid actorId,
        Guid quotaId,
        FixedQuotaChange change,
        ChangeFixedQuotaInput input,
        CancellationToken cancellationToken)
    {
        FixedQuota? quota = await FixedQuotaLookup.FindOwnAsync(fixedQuotas, vehicles, actorId, quotaId, cancellationToken);
        if (quota is null)
        {
            return Fail(QuotaErrors.NotFound());
        }

        if (quota.Status == QuotaStatus.Ended)
        {
            return Fail(QuotaErrors.Ended());
        }

        DateOnly today = BogotaClock.Today();
        DateOnly date = input.Date ?? today;
        Error? error = change switch
        {
            FixedQuotaChange.Pause => await PauseAsync(quota, date, today, cancellationToken),
            FixedQuotaChange.Resume => await ResumeAsync(quota, date, today, cancellationToken),
            FixedQuotaChange.ChangeAmount => ChangeAmount(quota, date, input.Amount),
            _ => End(quota, date, today)
        };
        if (error is not null)
        {
            return Fail(error);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        FixedQuotaWithStanding saved = (await quotaReader.ReadOneAsync(actorId, quotaId, cancellationToken))!;
        FixedQuotaOutput output = FixedQuotaReader.ToOutput(saved);

        return Result<FixedQuotaOutput>.Success(output);
    }

    private async Task<Error?> PauseAsync(FixedQuota quota, DateOnly date, DateOnly today, CancellationToken cancellationToken)
    {
        if (quota.Status == QuotaStatus.Paused)
        {
            return QuotaErrors.AlreadyPaused();
        }

        DateOnly? lastChange = await LastPauseOrResumeAsync(quota.Id, cancellationToken);
        bool isInvalidDate = date > today || date < quota.StartDate || (lastChange is not null && date < lastChange);
        if (isInvalidDate)
        {
            return QuotaErrors.InvalidDate();
        }

        AddEntry(quota.Id, date, QuotaEntryType.Pause, null);
        quota.Status = QuotaStatus.Paused;

        return null;
    }

    private async Task<Error?> ResumeAsync(FixedQuota quota, DateOnly date, DateOnly today, CancellationToken cancellationToken)
    {
        if (quota.Status != QuotaStatus.Paused)
        {
            return QuotaErrors.NotPaused();
        }

        DateOnly? pausedOn = await LastPauseOrResumeAsync(quota.Id, cancellationToken);
        bool isInvalidDate = date > today || (pausedOn is not null && date < pausedOn);
        if (isInvalidDate)
        {
            return QuotaErrors.InvalidDate();
        }

        AddEntry(quota.Id, date, QuotaEntryType.Resume, null);
        quota.Status = QuotaStatus.Active;

        return null;
    }

    private Error? ChangeAmount(FixedQuota quota, DateOnly fromDate, decimal? amount)
    {
        if (!MovementAmount.IsValid(amount))
        {
            return MovementErrors.InvalidAmount();
        }

        if (fromDate < quota.StartDate)
        {
            return QuotaErrors.InvalidDate();
        }

        AddEntry(quota.Id, fromDate, QuotaEntryType.AmountChange, amount);

        return null;
    }

    private static Error? End(FixedQuota quota, DateOnly date, DateOnly today)
    {
        bool isInvalidDate = date > today || date < quota.StartDate;
        if (isInvalidDate)
        {
            return QuotaErrors.InvalidDate();
        }

        quota.EndDate = date;
        quota.Status = QuotaStatus.Ended;

        return null;
    }

    private async Task<DateOnly?> LastPauseOrResumeAsync(Guid quotaId, CancellationToken cancellationToken)
    {
        DateOnly? last = await entries.Query()
            .Where(entry => entry.FixedQuotaId == quotaId
                && (entry.Type == QuotaEntryType.Pause || entry.Type == QuotaEntryType.Resume))
            .OrderByDescending(entry => entry.Date)
            .Select(entry => (DateOnly?)entry.Date)
            .FirstOrDefaultAsync(cancellationToken);

        return last;
    }

    private void AddEntry(Guid quotaId, DateOnly date, QuotaEntryType type, decimal? amount)
    {
        entries.Add(new FixedQuotaEntry { FixedQuotaId = quotaId, Date = date, Type = type, Amount = amount });
    }

    private static Result<FixedQuotaOutput> Fail(Error error)
    {
        return Result<FixedQuotaOutput>.Failure(error);
    }
}
