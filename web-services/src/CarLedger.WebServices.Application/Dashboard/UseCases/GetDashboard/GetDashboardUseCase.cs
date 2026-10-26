using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Application.Dashboard.Engine;
using CarLedger.WebServices.Application.Dashboard.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;

/// <summary>Dashboard (Inicio) numbers per design §6.6 and §8.2.</summary>
public sealed class GetDashboardUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IPeriodResultsEngine engine,
    ICachePort cache,
    IValidator<GetDashboardInput> validator) : IGetDashboardUseCase
{
    public async Task<Result<GetDashboardOutput>> ExecuteAsync(
        GetDashboardInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetDashboardOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<GetDashboardOutput>.Failure(profile.Status, profile.Messages);
        }

        var period = ResolvePeriod(input);
        var scopeKey = input.VehicleId is { } scoped
            ? scoped.ToString("D")
            : "all";
        var periodKey = period.IsMonth
            ? $"m:{period.Year:D4}-{period.Month:D2}"
            : $"y:{period.Year:D4}";
        var cacheKey = CacheKeys.Dashboard(profile.Data!.Id, scopeKey, periodKey);
        var cached = await cache.GetAsync<GetDashboardOutput>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return Result<GetDashboardOutput>.Success(cached);
        }

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            profile.Data.Id,
            cancellationToken);
        var ownedIds = ownerships.Select(ownership => ownership.VehicleId).ToHashSet();
        if (input.VehicleId is { } scopedId)
        {
            if (!ownedIds.Contains(scopedId))
            {
                return Result<GetDashboardOutput>.Failure(
                    ResultStatus.NotFound,
                    new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
            }

            ownedIds = [scopedId];
        }

        var vehicles = ownedIds.Count == 0
            ? Array.Empty<Vehicle>()
            : (await vehicleReadRepository.ListAsync(
                vehicle => ownedIds.Contains(vehicle.Id) && vehicle.Status == VehicleStatuses.Active,
                cancellationToken)).ToArray();

        var scope = vehicles.Select(vehicle => vehicle.Id).ToArray();
        var dataSet = await engine.LoadAsync(scope, period.To, cancellationToken);
        var aggregate = PeriodAggregator.ComputeScope(dataSet, scope, period.From, period.To);

        var names = await VehicleNaming.ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicles,
            cancellationToken);
        var vehiclesById = vehicles.ToDictionary(vehicle => vehicle.Id);

        var vehicleItems = aggregate.Vehicles
            .OrderByDescending(result => result.Expenses)
            .ThenBy(result => vehiclesById[result.VehicleId].Plate, StringComparer.OrdinalIgnoreCase)
            .Select(result =>
            {
                var vehicle = vehiclesById[result.VehicleId];
                var vehicleNames = names.TryGetValue(vehicle.Id, out var found)
                    ? found
                    : VehicleNaming.CatalogNames.Empty;
                return new DashboardVehicleItem
                {
                    VehicleId = vehicle.Id,
                    Name = VehicleNaming.BuildDisplayName(vehicleNames, vehicle.Plate),
                    Plate = vehicle.Plate,
                    Use = result.Use,
                    Expenses = result.Expenses,
                    Incomes = result.Incomes,
                    Result = result.Result,
                    ResultKind = result.ResultKind,
                    Km = result.Km,
                    CostPerKm = result.CostPerKm,
                    KmPerGallon = result.KmPerGallon,
                    KmPerGallonSuspect = result.KmPerGallonSuspect
                };
            })
            .ToArray();

        IReadOnlyList<DashboardMonthItem> monthly = period.IsMonth
            ? Array.Empty<DashboardMonthItem>()
            : dataSet.MonthlyByCategory(scope, period.Year)
                .Select((bucket, index) => new DashboardMonthItem
                {
                    Month = index + 1,
                    Fuel = Amount(bucket, ExpenseCategoryCodes.Fuel),
                    Maintenance = Amount(bucket, ExpenseCategoryCodes.Maintenance),
                    Documents = Amount(bucket, ExpenseCategoryCodes.Documents),
                    Other = Amount(bucket, ExpenseCategoryCodes.Other)
                })
                .ToArray();

        var output = new GetDashboardOutput
        {
            Period = new PeriodItem
            {
                Type = period.Type,
                Year = period.Year,
                Month = period.Month,
                From = period.From,
                To = period.To
            },
            DisplayMode = aggregate.DisplayMode,
            Totals = new DashboardTotalsItem
            {
                Expenses = aggregate.Expenses,
                Incomes = aggregate.Incomes,
                Result = aggregate.Result,
                ResultKind = aggregate.ResultKind,
                KmTotal = aggregate.KmTotal,
                CostPerKm = aggregate.CostPerKm,
                MonthlyAverage = PeriodAggregator.MonthlyAverage(dataSet, scope, period, aggregate.Expenses),
                Comparison = PeriodAggregator.Compare(dataSet, scope, aggregate, period)
            },
            Vehicles = vehicleItems,
            Categories = BuildCategories(aggregate),
            Monthly = monthly
        };

        await cache.SetAsync(cacheKey, output, CacheKeys.DashboardTtl, cancellationToken);
        return Result<GetDashboardOutput>.Success(output);
    }

    private static PeriodRange ResolvePeriod(GetDashboardInput input)
    {
        var today = ColombiaCalendar.Today();
        var year = input.Year ?? today.Year;
        var type = string.IsNullOrWhiteSpace(input.Period)
            ? PeriodRange.MonthType
            : input.Period.Trim().ToLowerInvariant();

        return type == PeriodRange.YearType
            ? PeriodRange.ForYear(year)
            : PeriodRange.ForMonth(year, input.Month ?? (year == today.Year ? today.Month : 1));
    }

    private static IReadOnlyList<DashboardCategoryItem> BuildCategories(PeriodAggregate aggregate)
    {
        var totals = new Dictionary<string, decimal>();
        foreach (var vehicle in aggregate.Vehicles)
        {
            foreach (var (code, amount) in vehicle.ExpensesByCategory)
            {
                totals[code] = totals.GetValueOrDefault(code) + amount;
            }
        }

        var positive = totals
            .Where(pair => pair.Value > 0)
            .OrderByDescending(pair => pair.Value)
            .ToArray();
        var sum = positive.Sum(pair => pair.Value);
        if (sum <= 0)
        {
            return [];
        }

        // Largest-remainder rounding so the whole percentages add up to exactly 100.
        var exact = positive.Select(pair => pair.Value * 100m / sum).ToArray();
        var percents = exact.Select(value => (int)Math.Floor(value)).ToArray();
        var missing = 100 - percents.Sum();
        foreach (var index in Enumerable.Range(0, exact.Length)
                     .OrderByDescending(index => exact[index] - percents[index])
                     .Take(missing))
        {
            percents[index]++;
        }

        return positive
            .Select((pair, index) => new DashboardCategoryItem
            {
                Code = pair.Key,
                Label = ExpenseCategoryCodes.Label(pair.Key),
                Amount = pair.Value,
                Percent = percents[index]
            })
            .ToArray();
    }

    private static decimal Amount(IReadOnlyDictionary<string, decimal> bucket, string code) =>
        bucket.TryGetValue(code, out var amount) ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : 0m;
}
