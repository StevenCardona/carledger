using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;

namespace CarLedger.WebServices.Application.Dashboard.Engine;

/// <summary>
/// In-memory snapshot of the events of a vehicle scope. Computes the numbers of design §6.6
/// for any period that ends on or before the load date.
/// </summary>
public sealed class PeriodDataSet
{
    private static readonly IReadOnlyDictionary<string, decimal> NoCategories =
        new Dictionary<string, decimal>();

    private readonly Dictionary<Guid, Vehicle> _vehicles;
    private readonly Dictionary<Guid, VehicleClass> _classes;
    private readonly Dictionary<Guid, string> _currentActivityType;
    private readonly Dictionary<Guid, string> _categoryCodeById;
    private readonly ILookup<Guid, Expense> _expenses;
    private readonly ILookup<Guid, Income> _incomes;
    private readonly Dictionary<Guid, List<FuelLog>> _fuelLogs;
    private readonly Dictionary<Guid, List<(DateOnly Date, int Odometer)>> _readings;

    internal PeriodDataSet(
        IReadOnlyList<Vehicle> vehicles,
        IReadOnlyList<VehicleClass> classes,
        IReadOnlyList<VehicleActivity> currentActivities,
        IReadOnlyList<Expense> expenses,
        IReadOnlyList<Income> incomes,
        IReadOnlyList<FuelLog> fuelLogs,
        IReadOnlyList<VehicleFieldChange> fieldChanges,
        IReadOnlyList<ExpenseCategory> categories)
    {
        _vehicles = vehicles.ToDictionary(vehicle => vehicle.Id);
        _classes = classes.ToDictionary(item => item.Id);
        _currentActivityType = currentActivities
            .GroupBy(activity => activity.VehicleId)
            .ToDictionary(group => group.Key, group => group.First().ActivityType);
        _categoryCodeById = categories.ToDictionary(
            category => category.Id,
            category => ExpenseCategoryCodes.NormalizeLegacy(category.Code));
        _expenses = expenses.ToLookup(expense => expense.VehicleId);
        _incomes = incomes.ToLookup(income => income.VehicleId);
        _fuelLogs = fuelLogs
            .GroupBy(log => log.VehicleId)
            .ToDictionary(
                group => group.Key,
                group => group.OrderBy(log => log.EventDate).ThenBy(log => log.Odometer).ToList());
        _readings = BuildReadings(expenses, incomes, fuelLogs, fieldChanges);
    }

    public static PeriodDataSet Empty { get; } = new([], [], [], [], [], [], [], []);

    public IReadOnlyCollection<Vehicle> Vehicles => _vehicles.Values;

    public bool IsWork(Guid vehicleId) =>
        VehicleUseOf(vehicleId) == VehicleUses.Work;

    public string VehicleUseOf(Guid vehicleId) =>
        _currentActivityType.TryGetValue(vehicleId, out var type)
            ? VehicleActivityTypes.UseFor(type)
            : VehicleUses.Personal;

    /// <summary>Date of the oldest expense, income or fuel log among the vehicles; null when none.</summary>
    public DateOnly? OldestMovementDate(IEnumerable<Guid> vehicleIds)
    {
        DateOnly? oldest = null;
        foreach (var vehicleId in vehicleIds)
        {
            foreach (var expense in _expenses[vehicleId])
            {
                oldest = Min(oldest, expense.EventDate);
            }

            foreach (var income in _incomes[vehicleId])
            {
                oldest = Min(oldest, income.EventDate);
            }

            if (_fuelLogs.TryGetValue(vehicleId, out var logs))
            {
                foreach (var log in logs)
                {
                    oldest = Min(oldest, log.EventDate);
                }
            }
        }

        return oldest;
    }

    public decimal ExpensesBetween(IEnumerable<Guid> vehicleIds, DateOnly from, DateOnly to) =>
        vehicleIds.Sum(vehicleId => _expenses[vehicleId]
            .Where(expense => expense.EventDate >= from && expense.EventDate <= to)
            .Sum(expense => expense.Amount.Amount));

    public decimal IncomesBetween(IEnumerable<Guid> vehicleIds, DateOnly from, DateOnly to) =>
        vehicleIds.Sum(vehicleId => _incomes[vehicleId]
            .Where(income => income.EventDate >= from && income.EventDate <= to)
            .Sum(income => income.Amount.Amount));

    /// <summary>Expenses by category for each month of a year (index 0 = January).</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, decimal>> MonthlyByCategory(
        IEnumerable<Guid> vehicleIds,
        int year)
    {
        var buckets = Enumerable.Range(0, 12)
            .Select(_ => new Dictionary<string, decimal>())
            .ToArray();

        foreach (var vehicleId in vehicleIds)
        {
            foreach (var expense in _expenses[vehicleId].Where(expense => expense.EventDate.Year == year))
            {
                var bucket = buckets[expense.EventDate.Month - 1];
                var code = CategoryCode(expense.CategoryId);
                bucket[code] = bucket.GetValueOrDefault(code) + expense.Amount.Amount;
            }
        }

        return buckets;
    }

    public VehiclePeriodResult Compute(Guid vehicleId, DateOnly from, DateOnly to)
    {
        var use = VehicleUseOf(vehicleId);
        var expenses = _expenses[vehicleId]
            .Where(expense => expense.EventDate >= from && expense.EventDate <= to)
            .ToArray();
        var incomes = _incomes[vehicleId]
            .Where(income => income.EventDate >= from && income.EventDate <= to)
            .ToArray();

        var totalExpenses = Round2(expenses.Sum(expense => expense.Amount.Amount));
        var totalIncomes = Round2(incomes.Sum(income => income.Amount.Amount));

        var byCategory = expenses
            .GroupBy(expense => CategoryCode(expense.CategoryId))
            .ToDictionary(group => group.Key, group => Round2(group.Sum(expense => expense.Amount.Amount)));

        decimal? result;
        string? resultKind;
        if (use == VehicleUses.Work)
        {
            result = Round2(totalIncomes - totalExpenses);
            resultKind = "profit";
        }
        else if (totalIncomes > 0)
        {
            result = Round2(totalExpenses - totalIncomes);
            resultKind = "netCost";
        }
        else
        {
            result = null;
            resultKind = null;
        }

        var km = KmBetween(vehicleId, from, to);
        decimal? costPerKm = km > 0
            ? Math.Round(totalExpenses / km, 0, MidpointRounding.AwayFromZero)
            : null;

        var (kmPerGallon, suspect) = KmPerGallonFor(vehicleId, from, to);

        return new VehiclePeriodResult
        {
            VehicleId = vehicleId,
            Use = use,
            Expenses = totalExpenses,
            Incomes = totalIncomes,
            Result = result,
            ResultKind = resultKind,
            Km = km,
            CostPerKm = costPerKm,
            KmPerGallon = kmPerGallon,
            KmPerGallonSuspect = suspect,
            ExpensesByCategory = byCategory.Count == 0 ? NoCategories : byCategory
        };
    }

    /// <summary>Last reading of the period minus the base reading (design §6.6).</summary>
    private int KmBetween(Guid vehicleId, DateOnly from, DateOnly to)
    {
        if (!_readings.TryGetValue(vehicleId, out var readings))
        {
            return 0;
        }

        var inPeriod = readings
            .Where(reading => reading.Date >= from && reading.Date <= to)
            .OrderBy(reading => reading.Date)
            .ThenBy(reading => reading.Odometer)
            .ToArray();
        if (inPeriod.Length == 0)
        {
            return 0;
        }

        var last = inPeriod[^1].Odometer;
        var before = readings
            .Where(reading => reading.Date < from)
            .OrderBy(reading => reading.Date)
            .ThenBy(reading => reading.Odometer)
            .Select(reading => (int?)reading.Odometer)
            .LastOrDefault();
        var baseReading = before ?? inPeriod[0].Odometer;

        var delta = last - baseReading;
        return delta > 0 ? delta : 0;
    }

    /// <summary>
    /// Km between the last two consecutive full tanks (the last one inside the period) divided by the
    /// gallons poured since the first of them; null when two full tanks are missing.
    /// </summary>
    private (decimal? Value, bool Suspect) KmPerGallonFor(Guid vehicleId, DateOnly from, DateOnly to)
    {
        if (!_fuelLogs.TryGetValue(vehicleId, out var logs))
        {
            return (null, false);
        }

        var eligible = logs.Where(log => log.EventDate <= to).ToList();
        var fullIndexes = Enumerable.Range(0, eligible.Count)
            .Where(index => eligible[index].IsFullTank)
            .ToArray();
        if (fullIndexes.Length < 2)
        {
            return (null, false);
        }

        var secondIndex = fullIndexes[^1];
        var firstIndex = fullIndexes[^2];
        var second = eligible[secondIndex];
        var first = eligible[firstIndex];
        if (second.EventDate < from)
        {
            return (null, false);
        }

        var km = second.Odometer - first.Odometer;
        var gallons = eligible
            .Skip(firstIndex + 1)
            .Take(secondIndex - firstIndex)
            .Sum(log => log.Gallons);
        if (km <= 0 || gallons <= 0)
        {
            return (null, false);
        }

        var value = Math.Round(km / gallons, 1, MidpointRounding.AwayFromZero);
        var (min, max) = FuelEfficiencyRange(vehicleId);
        return (value, value < min || value > max);
    }

    private (decimal Min, decimal Max) FuelEfficiencyRange(Guid vehicleId)
    {
        if (!_vehicles.TryGetValue(vehicleId, out var vehicle)
            || !_classes.TryGetValue(vehicle.VehicleClassId, out var vehicleClass))
        {
            return (10m, 90m);
        }

        var code = vehicleClass.Code.ToLowerInvariant();
        var group = vehicleClass.Group.ToLowerInvariant();

        if (group == "moto" || code.Contains("moto", StringComparison.Ordinal))
        {
            return (60m, 300m);
        }

        if (group is "heavy" or "truck" or "bus"
            || code.Contains("truck", StringComparison.Ordinal)
            || code.Contains("camion", StringComparison.Ordinal)
            || code.Contains("bus", StringComparison.Ordinal))
        {
            return (3m, 40m);
        }

        return (10m, 90m);
    }

    private string CategoryCode(Guid categoryId) =>
        _categoryCodeById.TryGetValue(categoryId, out var code) ? code : ExpenseCategoryCodes.Other;

    private static Dictionary<Guid, List<(DateOnly Date, int Odometer)>> BuildReadings(
        IReadOnlyList<Expense> expenses,
        IReadOnlyList<Income> incomes,
        IReadOnlyList<FuelLog> fuelLogs,
        IReadOnlyList<VehicleFieldChange> fieldChanges)
    {
        var readings = new Dictionary<Guid, List<(DateOnly, int)>>();

        void Add(Guid vehicleId, DateOnly date, int odometer)
        {
            if (!readings.TryGetValue(vehicleId, out var list))
            {
                list = [];
                readings[vehicleId] = list;
            }

            list.Add((date, odometer));
        }

        foreach (var expense in expenses)
        {
            Add(expense.VehicleId, expense.EventDate, expense.Odometer);
        }

        foreach (var log in fuelLogs)
        {
            Add(log.VehicleId, log.EventDate, log.Odometer);
        }

        foreach (var income in incomes)
        {
            if (income.Odometer is int odometer)
            {
                Add(income.VehicleId, income.EventDate, odometer);
            }
        }

        foreach (var change in fieldChanges)
        {
            if (int.TryParse(change.NewValue, out var odometer))
            {
                Add(change.VehicleId, ColombiaCalendar.ToDate(change.ChangedAt), odometer);
            }
        }

        return readings;
    }

    private static DateOnly? Min(DateOnly? current, DateOnly candidate) =>
        current is null || candidate < current ? candidate : current;

    private static decimal Round2(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
