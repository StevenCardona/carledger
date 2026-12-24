using CarLedger.Application.Maintenance;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements.UseCases.GetVehicleHistory;

/// <summary>
/// The vehicle's history, newest first: fuel logs, expenses, incomes and quota exceptions paged together in SQL
/// (one UNION ALL query), then the page's movements loaded by id, and the totals of the months on the page.
/// </summary>
public class GetVehicleHistoryUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<Expense> expenses,
    IReadOnlyRepository<Income> incomes,
    IReadOnlyRepository<FixedQuotaEntry> quotaEntries,
    IReadOnlyRepository<MaintenanceRecord> maintenanceRecords,
    FuelLogReader fuelLogReader,
    ExpenseReader expenseReader,
    IncomeReader incomeReader,
    FixedQuotaReader quotaReader,
    MaintenanceRecordReader maintenanceReader)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    private const string DocumentsCategory = "documents_and_taxes";
    private const string MaintenanceCategory = "maintenance";

    public async Task<Result<HistoryOutput>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        GetVehicleHistoryInput input,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<HistoryOutput>.Failure(VehicleErrors.NotFound());
        }

        int page = Math.Max(input.Page, 1);
        int pageSize = input.PageSize <= 0 ? DefaultPageSize : Math.Min(input.PageSize, MaxPageSize);
        HistoryFilter filter = input.Filter;

        IQueryable<FuelLog>? fuelQuery = FuelLogsFor(vehicleId, filter);
        IQueryable<Expense>? expenseQuery = ExpensesFor(vehicleId, filter);
        IQueryable<Income>? incomeQuery = IncomesFor(vehicleId, filter);
        IQueryable<FixedQuotaEntry>? entryQuery = QuotaEntriesFor(vehicleId, filter);
        IQueryable<MaintenanceRecord>? maintenanceQuery = MaintenanceFor(vehicleId, filter);
        IQueryable<HistoryKey>? keys = Keys(fuelQuery, expenseQuery, incomeQuery, entryQuery, maintenanceQuery);
        if (keys is null)
        {
            HistoryOutput empty = new([], page, pageSize, 0, []);

            return Result<HistoryOutput>.Success(empty);
        }

        int total = await keys.CountAsync(cancellationToken);
        List<HistoryKey> pageKeys = await keys
            .OrderByDescending(key => key.Date)
            .ThenByDescending(key => key.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        List<HistoryItemOutput> items = await ItemsAsync(vehicleId, pageKeys, cancellationToken);
        List<HistoryMonthOutput> months = await MonthsAsync(actorId, vehicleId, filter, pageKeys, fuelQuery, expenseQuery, incomeQuery, maintenanceQuery, cancellationToken);
        HistoryOutput output = new(items, page, pageSize, total, months);

        return Result<HistoryOutput>.Success(output);
    }

    private IQueryable<FuelLog>? FuelLogsFor(Guid vehicleId, HistoryFilter filter)
    {
        bool includesFuel = filter is HistoryFilter.All or HistoryFilter.Fuel;
        if (!includesFuel)
        {
            return null;
        }

        IQueryable<FuelLog> query = fuelLogs.Query().Where(fuelLog => fuelLog.VehicleId == vehicleId);

        return query;
    }

    private IQueryable<Expense>? ExpensesFor(Guid vehicleId, HistoryFilter filter)
    {
        IQueryable<Expense> query = expenses.Query().Where(expense => expense.VehicleId == vehicleId);

        IQueryable<Expense>? filtered = filter switch
        {
            HistoryFilter.All => query,
            HistoryFilter.Documents => query.Where(expense => expense.Concept!.Category!.Code == DocumentsCategory),
            HistoryFilter.Maintenance => query.Where(expense => expense.Concept!.Category!.Code == MaintenanceCategory),
            _ => null
        };

        return filtered;
    }

    private IQueryable<Income>? IncomesFor(Guid vehicleId, HistoryFilter filter)
    {
        bool includesIncomes = filter is HistoryFilter.All or HistoryFilter.Income;
        if (!includesIncomes)
        {
            return null;
        }

        IQueryable<Income> query = incomes.Query().Where(income => income.VehicleId == vehicleId);

        return query;
    }

    /// <summary>
    /// The exceptions the user recorded (not the quota's own changes). The Income filter keeps the quotas paid to the
    /// user.
    /// </summary>
    private IQueryable<FixedQuotaEntry>? QuotaEntriesFor(Guid vehicleId, HistoryFilter filter)
    {
        bool includesEntries = filter is HistoryFilter.All or HistoryFilter.Income;
        if (!includesEntries)
        {
            return null;
        }

        IQueryable<FixedQuotaEntry> query = quotaEntries.Query()
            .Where(entry => entry.FixedQuota!.VehicleId == vehicleId
                && (entry.Type == QuotaEntryType.NotPaid
                    || entry.Type == QuotaEntryType.PartialPayment
                    || entry.Type == QuotaEntryType.NotApplicable
                    || entry.Type == QuotaEntryType.DebtPayment
                    || entry.Type == QuotaEntryType.Forgiveness));
        if (filter == HistoryFilter.Income)
        {
            query = query.Where(entry => entry.FixedQuota!.Direction == QuotaDirection.Incoming);
        }

        return query;
    }

    private IQueryable<MaintenanceRecord>? MaintenanceFor(Guid vehicleId, HistoryFilter filter)
    {
        bool includesMaintenance = filter is HistoryFilter.All or HistoryFilter.Maintenance;
        if (!includesMaintenance)
        {
            return null;
        }

        IQueryable<MaintenanceRecord> query = maintenanceRecords.Query().Where(record => record.VehicleId == vehicleId);

        return query;
    }

    private static IQueryable<HistoryKey>? Keys(
        IQueryable<FuelLog>? fuelQuery,
        IQueryable<Expense>? expenseQuery,
        IQueryable<Income>? incomeQuery,
        IQueryable<FixedQuotaEntry>? entryQuery,
        IQueryable<MaintenanceRecord>? maintenanceQuery)
    {
        List<IQueryable<HistoryKey>> parts = [];
        if (fuelQuery is not null)
        {
            parts.Add(fuelQuery.Select(fuelLog => new HistoryKey
            {
                Id = fuelLog.Id,
                Kind = (int)HistoryItemKind.FuelLog,
                Date = fuelLog.Date,
                CreatedAt = fuelLog.CreatedAt
            }));
        }

        if (expenseQuery is not null)
        {
            parts.Add(expenseQuery.Select(expense => new HistoryKey
            {
                Id = expense.Id,
                Kind = (int)HistoryItemKind.Expense,
                Date = expense.Date,
                CreatedAt = expense.CreatedAt
            }));
        }

        if (incomeQuery is not null)
        {
            parts.Add(incomeQuery.Select(income => new HistoryKey
            {
                Id = income.Id,
                Kind = (int)HistoryItemKind.Income,
                Date = income.Date,
                CreatedAt = income.CreatedAt
            }));
        }

        if (entryQuery is not null)
        {
            parts.Add(entryQuery.Select(entry => new HistoryKey
            {
                Id = entry.Id,
                Kind = (int)HistoryItemKind.QuotaEntry,
                Date = entry.Date,
                CreatedAt = entry.CreatedAt
            }));
        }

        if (maintenanceQuery is not null)
        {
            parts.Add(maintenanceQuery.Select(record => new HistoryKey
            {
                Id = record.Id,
                Kind = (int)HistoryItemKind.Maintenance,
                Date = record.Date,
                CreatedAt = record.CreatedAt
            }));
        }

        if (parts.Count == 0)
        {
            return null;
        }

        IQueryable<HistoryKey> union = parts[0];
        foreach (IQueryable<HistoryKey> part in parts.Skip(1))
        {
            union = union.Concat(part);
        }

        return union;
    }

    private async Task<List<HistoryItemOutput>> ItemsAsync(Guid vehicleId, List<HistoryKey> pageKeys, CancellationToken cancellationToken)
    {
        List<Guid> fuelLogIds = IdsOf(pageKeys, HistoryItemKind.FuelLog);
        List<Guid> expenseIds = IdsOf(pageKeys, HistoryItemKind.Expense);
        List<Guid> incomeIds = IdsOf(pageKeys, HistoryItemKind.Income);
        List<Guid> entryIds = IdsOf(pageKeys, HistoryItemKind.QuotaEntry);
        List<Guid> maintenanceIds = IdsOf(pageKeys, HistoryItemKind.Maintenance);
        Dictionary<Guid, FuelLogOutput> fuelOutputs = await fuelLogReader.ReadManyAsync(vehicleId, fuelLogIds, cancellationToken);
        Dictionary<Guid, ExpenseOutput> expenseOutputs = await expenseReader.ReadManyAsync(vehicleId, expenseIds, cancellationToken);
        Dictionary<Guid, IncomeOutput> incomeOutputs = await incomeReader.ReadManyAsync(vehicleId, incomeIds, cancellationToken);
        Dictionary<Guid, QuotaEntryHistoryOutput> entryOutputs = await QuotaEntriesAsync(entryIds, cancellationToken);
        Dictionary<Guid, MaintenanceRecordOutput> maintenanceOutputs = await maintenanceReader.ReadManyAsync(vehicleId, maintenanceIds, cancellationToken);

        List<HistoryItemOutput> items = [];
        foreach (HistoryKey key in pageKeys)
        {
            HistoryItemOutput item = (HistoryItemKind)key.Kind switch
            {
                HistoryItemKind.FuelLog => FromFuelLog(fuelOutputs[key.Id]),
                HistoryItemKind.Expense => FromExpense(expenseOutputs[key.Id]),
                HistoryItemKind.Income => FromIncome(incomeOutputs[key.Id]),
                HistoryItemKind.Maintenance => FromMaintenance(maintenanceOutputs[key.Id]),
                _ => FromQuotaEntry(entryOutputs[key.Id])
            };
            items.Add(item);
        }

        return items;
    }

    private static List<Guid> IdsOf(List<HistoryKey> pageKeys, HistoryItemKind kind)
    {
        List<Guid> ids = pageKeys.Where(key => key.Kind == (int)kind).Select(key => key.Id).ToList();

        return ids;
    }

    private async Task<Dictionary<Guid, QuotaEntryHistoryOutput>> QuotaEntriesAsync(List<Guid> entryIds, CancellationToken cancellationToken)
    {
        if (entryIds.Count == 0)
        {
            return [];
        }

        List<QuotaEntryHistoryOutput> outputs = await quotaEntries.Query()
            .Where(entry => entryIds.Contains(entry.Id))
            .Select(entry => new QuotaEntryHistoryOutput(
                entry.Id,
                entry.FixedQuotaId,
                entry.FixedQuota!.Direction,
                entry.Type,
                entry.Date,
                entry.Amount,
                entry.Note,
                entry.FixedQuota.Person == null ? null : entry.FixedQuota.Person.FullName,
                entry.FixedQuota.CounterpartyName))
            .ToListAsync(cancellationToken);

        Dictionary<Guid, QuotaEntryHistoryOutput> byId = outputs.ToDictionary(output => output.Id);

        return byId;
    }

    private static HistoryItemOutput FromFuelLog(FuelLogOutput fuelLog)
    {
        return new HistoryItemOutput(HistoryItemKind.FuelLog, fuelLog.Id, fuelLog.Date, fuelLog.Amount, fuelLog, null, null, null, null);
    }

    private static HistoryItemOutput FromExpense(ExpenseOutput expense)
    {
        return new HistoryItemOutput(HistoryItemKind.Expense, expense.Id, expense.Date, expense.Amount, null, expense, null, null, null);
    }

    private static HistoryItemOutput FromIncome(IncomeOutput income)
    {
        return new HistoryItemOutput(HistoryItemKind.Income, income.Id, income.Date, income.Amount, null, null, income, null, null);
    }

    private static HistoryItemOutput FromQuotaEntry(QuotaEntryHistoryOutput entry)
    {
        return new HistoryItemOutput(HistoryItemKind.QuotaEntry, entry.Id, entry.Date, entry.Amount ?? 0, null, null, null, entry, null);
    }

    private static HistoryItemOutput FromMaintenance(MaintenanceRecordOutput record)
    {
        return new HistoryItemOutput(HistoryItemKind.Maintenance, record.Id, record.Date, record.TotalCost, null, null, null, null, record);
    }

    private async Task<List<HistoryMonthOutput>> MonthsAsync(
        Guid actorId,
        Guid vehicleId,
        HistoryFilter filter,
        List<HistoryKey> pageKeys,
        IQueryable<FuelLog>? fuelQuery,
        IQueryable<Expense>? expenseQuery,
        IQueryable<Income>? incomeQuery,
        IQueryable<MaintenanceRecord>? maintenanceQuery,
        CancellationToken cancellationToken)
    {
        if (pageKeys.Count == 0)
        {
            return [];
        }

        DateOnly oldest = pageKeys.Min(key => key.Date);
        DateOnly newest = pageKeys.Max(key => key.Date);
        DateOnly from = new(oldest.Year, oldest.Month, 1);
        DateOnly to = new DateOnly(newest.Year, newest.Month, 1).AddMonths(1);

        List<MonthTotal> spent = [];
        List<MonthTotal> received = [];
        if (fuelQuery is not null)
        {
            spent.AddRange(await fuelQuery
                .Where(fuelLog => fuelLog.Date >= from && fuelLog.Date < to)
                .GroupBy(fuelLog => new { fuelLog.Date.Year, fuelLog.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(fuelLog => fuelLog.Amount) })
                .ToListAsync(cancellationToken));
        }

        if (expenseQuery is not null)
        {
            spent.AddRange(await expenseQuery
                .Where(expense => expense.Date >= from && expense.Date < to)
                .GroupBy(expense => new { expense.Date.Year, expense.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(expense => expense.Amount) })
                .ToListAsync(cancellationToken));
        }

        if (maintenanceQuery is not null)
        {
            spent.AddRange(await maintenanceQuery
                .Where(record => record.Date >= from && record.Date < to)
                .GroupBy(record => new { record.Date.Year, record.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(record => record.TotalCost) })
                .ToListAsync(cancellationToken));
        }

        if (incomeQuery is not null)
        {
            received.AddRange(await incomeQuery
                .Where(income => income.Date >= from && income.Date < to)
                .GroupBy(income => new { income.Date.Year, income.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(income => income.Amount) })
                .ToListAsync(cancellationToken));
        }

        bool includesQuotas = filter is HistoryFilter.All or HistoryFilter.Income;
        if (includesQuotas)
        {
            List<FixedQuotaWithStanding> quotas = await quotaReader.ReadAsync(
                actorId,
                query => query.Where(quota => quota.VehicleId == vehicleId),
                cancellationToken);
            foreach (FixedQuotaWithStanding quota in quotas)
            {
                bool isIncoming = quota.Quota.Direction == QuotaDirection.Incoming;
                if (!isIncoming && filter == HistoryFilter.Income)
                {
                    continue;
                }

                List<MonthTotal> paid = quota.Standing.Payments
                    .Where(payment => payment.Date >= from && payment.Date < to)
                    .GroupBy(payment => (payment.Date.Year, payment.Date.Month))
                    .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(payment => payment.Amount) })
                    .ToList();
                if (isIncoming)
                {
                    received.AddRange(paid);
                }
                else
                {
                    spent.AddRange(paid);
                }
            }
        }

        HashSet<(int Year, int Month)> pageMonths = pageKeys.Select(key => (key.Date.Year, key.Date.Month)).ToHashSet();
        List<HistoryMonthOutput> months = pageMonths
            .OrderByDescending(month => month.Year)
            .ThenByDescending(month => month.Month)
            .Select(month => new HistoryMonthOutput(
                month.Year,
                month.Month,
                spent.Where(total => total.Year == month.Year && total.Month == month.Month).Sum(total => total.Total),
                received.Where(total => total.Year == month.Year && total.Month == month.Month).Sum(total => total.Total)))
            .ToList();

        return months;
    }
}
