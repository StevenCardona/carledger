using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements.UseCases.GetVehicleHistory;

/// <summary>
/// The vehicle's history, newest first: fuel logs and expenses paged together in SQL (one UNION ALL query),
/// then the page's movements loaded by id, and the totals of the months on the page.
/// </summary>
public class GetVehicleHistoryUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<Expense> expenses,
    FuelLogReader fuelLogReader,
    ExpenseReader expenseReader)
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

        IQueryable<FuelLog>? fuelQuery = FuelLogsFor(vehicleId, input.Filter);
        IQueryable<Expense>? expenseQuery = ExpensesFor(vehicleId, input.Filter);
        IQueryable<HistoryKey>? keys = Keys(fuelQuery, expenseQuery);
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
        List<HistoryMonthOutput> months = await MonthsAsync(pageKeys, fuelQuery, expenseQuery, cancellationToken);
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

    private static IQueryable<HistoryKey>? Keys(IQueryable<FuelLog>? fuelQuery, IQueryable<Expense>? expenseQuery)
    {
        IQueryable<HistoryKey>? fuelKeys = fuelQuery?.Select(fuelLog => new HistoryKey
        {
            Id = fuelLog.Id,
            IsFuelLog = true,
            Date = fuelLog.Date,
            CreatedAt = fuelLog.CreatedAt
        });

        IQueryable<HistoryKey>? expenseKeys = expenseQuery?.Select(expense => new HistoryKey
        {
            Id = expense.Id,
            IsFuelLog = false,
            Date = expense.Date,
            CreatedAt = expense.CreatedAt
        });

        if (fuelKeys is not null && expenseKeys is not null)
        {
            IQueryable<HistoryKey> both = fuelKeys.Concat(expenseKeys);

            return both;
        }

        return fuelKeys ?? expenseKeys;
    }

    private async Task<List<HistoryItemOutput>> ItemsAsync(Guid vehicleId, List<HistoryKey> pageKeys, CancellationToken cancellationToken)
    {
        List<Guid> fuelLogIds = pageKeys.Where(key => key.IsFuelLog).Select(key => key.Id).ToList();
        List<Guid> expenseIds = pageKeys.Where(key => !key.IsFuelLog).Select(key => key.Id).ToList();
        Dictionary<Guid, FuelLogOutput> fuelOutputs = await fuelLogReader.ReadManyAsync(vehicleId, fuelLogIds, cancellationToken);
        Dictionary<Guid, ExpenseOutput> expenseOutputs = await expenseReader.ReadManyAsync(vehicleId, expenseIds, cancellationToken);

        List<HistoryItemOutput> items = [];
        foreach (HistoryKey key in pageKeys)
        {
            if (key.IsFuelLog)
            {
                FuelLogOutput fuelLog = fuelOutputs[key.Id];
                items.Add(new HistoryItemOutput(HistoryItemKind.FuelLog, fuelLog.Id, fuelLog.Date, fuelLog.Amount, fuelLog, null));
            }
            else
            {
                ExpenseOutput expense = expenseOutputs[key.Id];
                items.Add(new HistoryItemOutput(HistoryItemKind.Expense, expense.Id, expense.Date, expense.Amount, null, expense));
            }
        }

        return items;
    }

    private static async Task<List<HistoryMonthOutput>> MonthsAsync(
        List<HistoryKey> pageKeys,
        IQueryable<FuelLog>? fuelQuery,
        IQueryable<Expense>? expenseQuery,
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

        List<MonthTotal> totals = [];
        if (fuelQuery is not null)
        {
            List<MonthTotal> fuelTotals = await fuelQuery
                .Where(fuelLog => fuelLog.Date >= from && fuelLog.Date < to)
                .GroupBy(fuelLog => new { fuelLog.Date.Year, fuelLog.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(fuelLog => fuelLog.Amount) })
                .ToListAsync(cancellationToken);
            totals.AddRange(fuelTotals);
        }

        if (expenseQuery is not null)
        {
            List<MonthTotal> expenseTotals = await expenseQuery
                .Where(expense => expense.Date >= from && expense.Date < to)
                .GroupBy(expense => new { expense.Date.Year, expense.Date.Month })
                .Select(group => new MonthTotal { Year = group.Key.Year, Month = group.Key.Month, Total = group.Sum(expense => expense.Amount) })
                .ToListAsync(cancellationToken);
            totals.AddRange(expenseTotals);
        }

        HashSet<(int Year, int Month)> pageMonths = pageKeys.Select(key => (key.Date.Year, key.Date.Month)).ToHashSet();
        List<HistoryMonthOutput> months = totals
            .Where(total => pageMonths.Contains((total.Year, total.Month)))
            .GroupBy(total => (total.Year, total.Month))
            .OrderByDescending(group => group.Key.Year)
            .ThenByDescending(group => group.Key.Month)
            .Select(group => new HistoryMonthOutput(group.Key.Year, group.Key.Month, group.Sum(total => total.Total), 0))
            .ToList();

        return months;
    }
}
