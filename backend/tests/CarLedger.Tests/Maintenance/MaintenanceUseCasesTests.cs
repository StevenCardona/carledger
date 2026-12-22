using CarLedger.Application.Maintenance;
using CarLedger.Application.Maintenance.UseCases.CreateMaintenanceRecord;
using CarLedger.Application.Maintenance.UseCases.GetMaintenancePlan;
using CarLedger.Application.Maintenance.UseCases.ListWorkshopComparisons;
using CarLedger.Application.Maintenance.UseCases.SearchWorkshops;
using CarLedger.Application.Maintenance.UseCases.UpdateMaintenancePlanItem;
using CarLedger.Application.Maintenance.UseCases.UpdateMaintenanceRecord;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.GetVehicleHistory;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Maintenance;

public class MaintenanceUseCasesTests
{
    [Fact]
    public async Task TallerPerez_AndTallerPerezWithoutAccents_AreTheSameWorkshop()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(TallerPerez_AndTallerPerezWithoutAccents_AreTheSameWorkshop));

        MaintenanceRecordOutput first = (await scenario.CreateAsync(scenario.Oil(), 150_000m, "Taller Pérez", null)).Value!;
        MaintenanceRecordOutput second = (await scenario.CreateAsync(scenario.Oil(), 160_000m, "  taller   perez ", null)).Value!;
        IReadOnlyList<WorkshopOutput> found = await scenario.SearchWorkshopsAsync("PEREZ");

        Assert.Equal(first.WorkshopId, second.WorkshopId);
        Assert.Equal("Taller Pérez", second.WorkshopName);
        WorkshopOutput workshop = Assert.Single(found);
        Assert.Equal("Taller Pérez", workshop.Name);
    }

    [Fact]
    public async Task Create_WithoutKm_UsesTheLastKnown_AndOtherNeedsADescription()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithoutKm_UsesTheLastKnown_AndOtherNeedsADescription));

        Result<MaintenanceRecordOutput> created = await scenario.CreateAsync(scenario.Oil(), 150_000m, null, null);
        Result<MaintenanceRecordOutput> other = await scenario.CreateAsync([new MaintenanceItemInput(scenario.TypeId("other"), " ")], 50_000m, null, null);
        Result<MaintenanceRecordOutput> repeated = await scenario.CreateAsync([.. scenario.Oil(), .. scenario.Oil()], 50_000m, null, null);
        Result<MaintenanceRecordOutput> lowerKm = await scenario.CreateAsync(scenario.Oil(), 50_000m, null, 1_000);

        Assert.Equal(24_700, created.Value!.Km);
        Assert.Equal("maintenance.description_required", other.Error!.Code);
        Assert.Equal("maintenance.items_required", repeated.Error!.Code);
        Assert.Equal("odometer.regression", lowerKm.Error!.Code);
    }

    [Fact]
    public async Task Update_ReplacesTheItems_AndTheDateCannotChange()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Update_ReplacesTheItems_AndTheDateCannotChange));
        MaintenanceRecordOutput record = (await scenario.CreateAsync(scenario.Oil(), 150_000m, null, null)).Value!;

        Result<MaintenanceRecordOutput> updated = await scenario.UpdateAsync(
            record.Id,
            new UpdateMaintenanceRecordInput([new MaintenanceItemInput(scenario.TypeId("brakes"), null)], 90_000m, null, "Frenos Ya", null, null, 1.5m, true, null));
        Result<MaintenanceRecordOutput> moved = await scenario.UpdateAsync(
            record.Id,
            new UpdateMaintenanceRecordInput(scenario.Oil(), 90_000m, BogotaClock.Today().AddDays(-3), null, null, null, null, null, null));

        MaintenanceRecordItemOutput item = Assert.Single(updated.Value!.Items);
        Assert.Equal("brakes", item.Code);
        Assert.True(updated.Value.IsCorrective);
        Assert.Equal("Frenos Ya", updated.Value.WorkshopName);
        Assert.Equal("movement.date_locked", moved.Error!.Code);
    }

    [Fact]
    public async Task Plan_OilLastAt20000_Now24700_Driving25KmADay_Leaves300Km_About12Days()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Plan_OilLastAt20000_Now24700_Driving25KmADay_Leaves300Km_About12Days));
        await scenario.SeedRecordAsync("oil_and_filter", BogotaClock.Today().AddDays(-150), 20_000, null, 150_000m);

        MaintenancePlanOutput plan = (await scenario.PlanAsync()).Value!;

        MaintenancePlanItemOutput oil = plan.Items.Single(item => item.Code == "oil_and_filter");
        Assert.Equal(25m, plan.KmPerDay);
        Assert.Equal(24_700, plan.CurrentKm);
        Assert.Equal(300, oil.RemainingKm);
        Assert.Equal(BogotaClock.Today().AddDays(12), oil.EstimatedDate);
        Assert.Equal(MaintenanceLastSource.Record, oil.LastSource);
        Assert.Equal(ObligationStatus.DueSoon, oil.Status);
        Assert.Equal("oil_and_filter", plan.Items[0].Code);
        Assert.DoesNotContain(plan.Items, item => item.Code == "general_check");
    }

    [Fact]
    public async Task PlanItem_ChangeInterval_RemoveItem_AndEnterTheLastOne()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(PlanItem_ChangeInterval_RemoveItem_AndEnterTheLastOne));

        Result<MaintenancePlanOutput> noInterval = await scenario.UpdatePlanAsync("oil_and_filter", new UpdateMaintenancePlanItemInput(null, null, true, null, null));
        Result<MaintenancePlanOutput> futureDate = await scenario.UpdatePlanAsync(
            "oil_and_filter", new UpdateMaintenancePlanItemInput(5000, null, true, BogotaClock.Today().AddDays(1), null));
        await scenario.UpdatePlanAsync("brakes", new UpdateMaintenancePlanItemInput(null, null, false, null, null));
        MaintenancePlanOutput plan = (await scenario.UpdatePlanAsync(
            "oil_and_filter", new UpdateMaintenancePlanItemInput(8000, null, true, BogotaClock.Today().AddDays(-20), 24_000))).Value!;

        MaintenancePlanItemOutput oil = plan.Items.Single(item => item.Code == "oil_and_filter");
        MaintenancePlanItemOutput brakes = plan.Items.Single(item => item.Code == "brakes");
        Assert.Equal("maintenance.interval_required", noInterval.Error!.Code);
        Assert.Equal("maintenance.invalid_last_done", futureDate.Error!.Code);
        Assert.Equal(8000, oil.IntervalKm);
        Assert.True(oil.IsCustomized);
        Assert.Equal(MaintenanceLastSource.Entered, oil.LastSource);
        Assert.Equal(7300, oil.RemainingKm);
        Assert.False(brakes.IsActive);
        Assert.Equal(ObligationStatus.NoData, brakes.Status);
        Assert.Equal("brakes", plan.Items[^1].Code);
    }

    [Fact]
    public async Task Comparison_UsesOnlySingleTypeRecords_AndShowsTheDifference()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Comparison_UsesOnlySingleTypeRecords_AndShowsTheDifference));
        await scenario.CreateAsync(scenario.Oil(), 180_000m, "Taller A", null);
        await scenario.CreateAsync(scenario.Oil(), 140_000m, "Taller B", null);
        await scenario.CreateAsync([.. scenario.Oil(), new MaintenanceItemInput(scenario.TypeId("brakes"), null)], 60_000m, "Taller C", null);

        IReadOnlyList<WorkshopComparisonOutput> comparisons = (await scenario.ComparisonsAsync()).Value!;

        WorkshopComparisonOutput comparison = Assert.Single(comparisons);
        Assert.Equal("oil_and_filter", comparison.Code);
        Assert.Equal("Taller A", comparison.ExpensiveWorkshopName);
        Assert.Equal("Taller B", comparison.CheapWorkshopName);
        Assert.Equal(40_000m, comparison.Difference);
    }

    [Fact]
    public async Task History_MaintenanceFilter_ListsTheRecords_AndTheMonthCountsThem()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(History_MaintenanceFilter_ListsTheRecords_AndTheMonthCountsThem));
        await scenario.CreateAsync(scenario.Oil(), 150_000m, null, null);

        HistoryOutput history = (await scenario.HistoryAsync(HistoryFilter.Maintenance)).Value!;

        HistoryItemOutput item = Assert.Single(history.Items);
        Assert.Equal(HistoryItemKind.Maintenance, item.Kind);
        Assert.Equal(150_000m, item.Maintenance!.TotalCost);
        Assert.Equal(150_000m, history.Months[0].Spent);
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId, Dictionary<string, Guid> typeIds)
    {
        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            context.Add(municipality);
            context.Add(user);
            Vehicle car = new()
            {
                UserId = user.Id,
                Plate = "ABC123",
                Type = VehicleType.Car,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark",
                Year = 2018,
                RegistrationMunicipalityId = municipality.Id
            };
            context.Add(car);
            Dictionary<string, Guid> typeIds = [];
            string[] codes = ["oil_and_filter", "brakes", "battery", "general_check", "other"];
            for (int index = 0; index < codes.Length; index++)
            {
                MaintenanceType type = new() { Code = codes[index], Name = codes[index], SortOrder = index, RequiresDescription = codes[index] == "other" };
                context.Add(type);
                typeIds[codes[index]] = type.Id;
            }

            DateOnly today = BogotaClock.Today();
            context.Add(new OdometerReading { VehicleId = car.Id, Km = 23_950, ReadingDate = today.AddDays(-30), Source = OdometerSource.Initial });
            context.Add(new OdometerReading { VehicleId = car.Id, Km = 24_700, ReadingDate = today, Source = OdometerSource.Manual });
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, car.Id, typeIds);
        }

        public Guid TypeId(string code)
        {
            return typeIds[code];
        }

        public List<MaintenanceItemInput> Oil()
        {
            return [new MaintenanceItemInput(typeIds["oil_and_filter"], null)];
        }

        public async Task SeedRecordAsync(string code, DateOnly date, int km, Guid? workshopId, decimal totalCost)
        {
            MaintenanceRecord record = new() { VehicleId = vehicleId, Date = date, Km = km, WorkshopId = workshopId, TotalCost = totalCost };
            context.Add(record);
            context.Add(new MaintenanceRecordItem { MaintenanceRecordId = record.Id, MaintenanceTypeId = typeIds[code] });
            await context.SaveChangesAsync();
        }

        public Task<Result<MaintenanceRecordOutput>> CreateAsync(List<MaintenanceItemInput> items, decimal totalCost, string? workshopName, int? km)
        {
            CreateMaintenanceRecordUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<MaintenanceRecord>(context),
                new Repository<MaintenanceRecordItem>(context),
                new Repository<Workshop>(context),
                new Repository<OdometerReading>(context),
                new Repository<MaintenanceType>(context),
                new UnitOfWork(context),
                RecordReader());
            CreateMaintenanceRecordInput input = new(items, totalCost, km, null, workshopName, null, null, null, null, null);

            return useCase.ExecuteAsync(userId, vehicleId, input, CancellationToken.None);
        }

        public Task<Result<MaintenanceRecordOutput>> UpdateAsync(Guid recordId, UpdateMaintenanceRecordInput input)
        {
            UpdateMaintenanceRecordUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<MaintenanceRecord>(context),
                new Repository<MaintenanceRecordItem>(context),
                new Repository<Workshop>(context),
                new Repository<MaintenanceType>(context),
                new UnitOfWork(context),
                RecordReader());

            return useCase.ExecuteAsync(userId, vehicleId, recordId, input, CancellationToken.None);
        }

        public Task<IReadOnlyList<WorkshopOutput>> SearchWorkshopsAsync(string query)
        {
            SearchWorkshopsUseCase useCase = new(new Repository<Workshop>(context));

            return useCase.ExecuteAsync(userId, query, CancellationToken.None);
        }

        public Task<Result<MaintenancePlanOutput>> PlanAsync()
        {
            GetMaintenancePlanUseCase useCase = new(new Repository<Vehicle>(context), PlanReader());

            return useCase.ExecuteAsync(userId, vehicleId, CancellationToken.None);
        }

        public Task<Result<MaintenancePlanOutput>> UpdatePlanAsync(string code, UpdateMaintenancePlanItemInput input)
        {
            UpdateMaintenancePlanItemUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<MaintenanceType>(context),
                new Repository<MaintenancePlanItem>(context),
                new Repository<OdometerReading>(context),
                new UnitOfWork(context),
                PlanReader());

            return useCase.ExecuteAsync(userId, vehicleId, typeIds[code], input, CancellationToken.None);
        }

        public Task<Result<IReadOnlyList<WorkshopComparisonOutput>>> ComparisonsAsync()
        {
            ListWorkshopComparisonsUseCase useCase = new(new Repository<Vehicle>(context), new Repository<MaintenanceRecord>(context), TestRules.Maintenance);

            return useCase.ExecuteAsync(userId, vehicleId, CancellationToken.None);
        }

        public Task<Result<HistoryOutput>> HistoryAsync(HistoryFilter filter)
        {
            GetVehicleHistoryUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<FuelLog>(context),
                new Repository<Expense>(context),
                new Repository<Income>(context),
                new Repository<FixedQuotaEntry>(context),
                new Repository<MaintenanceRecord>(context),
                new FuelLogReader(new Repository<FuelLog>(context), new Repository<Attachment>(context)),
                new ExpenseReader(new Repository<Expense>(context), new Repository<Attachment>(context)),
                new IncomeReader(new Repository<Income>(context)),
                new FixedQuotaReader(new Repository<FixedQuota>(context), new Repository<FixedQuotaEntry>(context)),
                RecordReader());

            return useCase.ExecuteAsync(userId, vehicleId, new GetVehicleHistoryInput(filter, 1, 20), CancellationToken.None);
        }

        private MaintenanceRecordReader RecordReader()
        {
            MaintenanceRecordReader reader = new(
                new Repository<MaintenanceRecord>(context), new Repository<MaintenanceRecordItem>(context), new Repository<Attachment>(context));

            return reader;
        }

        private MaintenancePlanReader PlanReader()
        {
            MaintenancePlanReader reader = new(
                new Repository<MaintenanceType>(context),
                new Repository<MaintenancePlanItem>(context),
                new Repository<MaintenanceRecord>(context),
                new Repository<OdometerReading>(context),
                new Repository<User>(context),
                TestRules.Vehicle,
                TestRules.Maintenance);

            return reader;
        }
    }
}
