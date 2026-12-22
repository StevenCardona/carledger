using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.AddQuotaEntry;

/// <summary>
/// Records an exception of a fixed quota: not paid, partial payment, not applicable (one due date or a range),
/// payment of debt or write-off. Everything else stays assumed paid.
/// </summary>
public class AddQuotaEntryUseCase(
    IRepository<FixedQuotaEntry> entries,
    IUnitOfWork unitOfWork,
    FixedQuotaReader quotaReader)
{
    public const int MaxNoteLength = 500;

    public async Task<Result<FixedQuotaOutput>> ExecuteAsync(
        Guid actorId,
        Guid quotaId,
        AddQuotaEntryInput input,
        CancellationToken cancellationToken)
    {
        FixedQuotaWithStanding? current = await quotaReader.ReadOneAsync(actorId, quotaId, cancellationToken);
        if (current is null)
        {
            return Fail(QuotaErrors.NotFound());
        }

        bool isException = input.Type is QuotaEntryType.NotPaid or QuotaEntryType.PartialPayment or QuotaEntryType.NotApplicable
            or QuotaEntryType.DebtPayment or QuotaEntryType.Forgiveness;
        if (!isException)
        {
            return Fail(QuotaErrors.InvalidEntryType());
        }

        DateOnly today = BogotaClock.Today();
        DateOnly date = input.Date ?? today;
        bool isInvalidDate = date > today || date < current.Quota.StartDate;
        if (isInvalidDate)
        {
            return Fail(QuotaErrors.InvalidDate());
        }

        string? note = MovementText.Clean(input.Note);
        if (note is not null && note.Length > MaxNoteLength)
        {
            return Fail(MovementErrors.FieldTooLong("note"));
        }

        QuotaEntryType type = input.Type!.Value;
        Result<List<FixedQuotaEntry>> newEntries = type switch
        {
            QuotaEntryType.NotPaid or QuotaEntryType.NotApplicable => ForDueDates(current, type, date, input.ToDate, today, note),
            QuotaEntryType.PartialPayment => ForPartialPayment(current, date, input.Amount, note),
            _ => ForDebt(current, type, date, input.Amount, note)
        };
        if (newEntries.Error is not null)
        {
            return Fail(newEntries.Error);
        }

        foreach (FixedQuotaEntry entry in newEntries.Value!)
        {
            entries.Add(entry);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        FixedQuotaWithStanding saved = (await quotaReader.ReadOneAsync(actorId, quotaId, cancellationToken))!;
        FixedQuotaOutput output = FixedQuotaReader.ToOutput(saved);

        return Result<FixedQuotaOutput>.Success(output);
    }

    private static Result<List<FixedQuotaEntry>> ForDueDates(
        FixedQuotaWithStanding current,
        QuotaEntryType type,
        DateOnly date,
        DateOnly? toDate,
        DateOnly today,
        string? note)
    {
        DateOnly lastDate = toDate ?? date;
        bool isInvalidRange = lastDate < date || lastDate > today;
        if (isInvalidRange)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.InvalidDate());
        }

        List<QuotaPeriod> periods = current.Standing.Periods
            .Where(period => period.DueDate >= date && period.DueDate <= lastDate && period.State != QuotaPeriodState.Paused)
            .ToList();
        if (periods.Count == 0)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.NotDue());
        }

        bool hasException = periods.Any(period => period.State != QuotaPeriodState.Paid);
        if (hasException)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.EntryExists());
        }

        List<FixedQuotaEntry> created = periods
            .Select(period => new FixedQuotaEntry
            {
                FixedQuotaId = current.Quota.Id,
                Date = period.DueDate,
                Type = type,
                Amount = type == QuotaEntryType.NotPaid ? period.Amount : null,
                Note = note
            })
            .ToList();

        return Result<List<FixedQuotaEntry>>.Success(created);
    }

    private static Result<List<FixedQuotaEntry>> ForPartialPayment(FixedQuotaWithStanding current, DateOnly date, decimal? amount, string? note)
    {
        QuotaPeriod? period = current.Standing.Periods
            .FirstOrDefault(candidate => candidate.DueDate == date && candidate.State != QuotaPeriodState.Paused);
        if (period is null)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.NotDue());
        }

        if (period.State != QuotaPeriodState.Paid)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.EntryExists());
        }

        bool isValidPartial = MovementAmount.IsValid(amount) && amount < period.Amount;
        if (!isValidPartial)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.InvalidPartial());
        }

        FixedQuotaEntry entry = new()
        {
            FixedQuotaId = current.Quota.Id,
            Date = date,
            Type = QuotaEntryType.PartialPayment,
            Amount = amount,
            Note = note
        };

        return Result<List<FixedQuotaEntry>>.Success([entry]);
    }

    private static Result<List<FixedQuotaEntry>> ForDebt(
        FixedQuotaWithStanding current,
        QuotaEntryType type,
        DateOnly date,
        decimal? amount,
        string? note)
    {
        decimal balance = current.Standing.Balance;
        if (balance <= 0)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.NoDebt());
        }

        decimal? value = type == QuotaEntryType.Forgiveness && amount is null ? balance : amount;
        if (!MovementAmount.IsValid(value))
        {
            return Result<List<FixedQuotaEntry>>.Failure(MovementErrors.InvalidAmount());
        }

        if (value > balance)
        {
            return Result<List<FixedQuotaEntry>>.Failure(QuotaErrors.PaymentExceedsDebt());
        }

        FixedQuotaEntry entry = new()
        {
            FixedQuotaId = current.Quota.Id,
            Date = date,
            Type = type,
            Amount = value,
            Note = note
        };

        return Result<List<FixedQuotaEntry>>.Success([entry]);
    }

    private static Result<FixedQuotaOutput> Fail(Error error)
    {
        return Result<FixedQuotaOutput>.Failure(error);
    }
}
