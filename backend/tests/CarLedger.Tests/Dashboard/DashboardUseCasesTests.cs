using CarLedger.Application.Dashboard;
using CarLedger.Application.Dashboard.UseCases.DismissTip;
using CarLedger.Application.Dashboard.UseCases.GetDashboardSummary;
using CarLedger.Application.Dashboard.UseCases.GetTip;
using CarLedger.Application.Dashboard.UseCases.ListUpcoming;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Dashboard;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Dashboard;

public class DashboardUseCasesTests
{
    [Fact]
    public async Task Summary_APersonalMotoATaxiAndASchoolBuseta_AddsUpTheMonthAndRanksTheVehicles()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Summary_APersonalMotoATaxiAndASchoolBuseta_AddsUpTheMonthAndRanksTheVehicles));
        Vehicle moto = await scenario.AddVehicleAsync("ABC12D", VehicleType.Motorcycle, ServiceType.Private, Modality.PersonalUse);
        Vehicle taxi = await scenario.AddVehicleAsync("WPQ123", VehicleType.Taxi, ServiceType.Public, Modality.Taxi);
        Vehicle buseta = await scenario.AddVehicleAsync("SXT456", VehicleType.Minibus, ServiceType.Public, Modality.SpecialSchool);
        await scenario.AddFuelAsync(moto.Id, 100_000m);
        await scenario.AddExpenseAsync(moto.Id, scenario.OtherConceptId, 50_000m);
        await scenario.AddIncomeAsync(taxi.Id, 2_000_000m);
        await scenario.AddFuelAsync(taxi.Id, 300_000m);
        await scenario.AddIncomeAsync(buseta.Id, 1_500_000m);
        await scenario.AddExpenseAsync(buseta.Id, scenario.OperationConceptId, 400_000m);
        await scenario.AddIncomingMonthlyQuotaAsync(taxi.Id, 250_000m);

        Result<DashboardSummaryOutput> result = await scenario.SummaryAsync(null);

        Assert.True(result.IsSuccess);
        DashboardSummaryOutput summary = result.Value!;
        Assert.Equal(3_500_000m, summary.Received);
        Assert.Equal(850_000m, summary.Spent);
        Assert.Equal(2_650_000m, summary.LeftOver);
        Assert.Equal(MonthlyResultKind.Profit, summary.Result.Kind);
        Assert.Equal(250_000m, summary.OwedToYou);
        Assert.Equal("Carlos", summary.MainDebtor!.PersonName);
        Assert.Null(summary.Previous);
        Assert.Equal(["WPQ123", "SXT456", "ABC12D"], summary.Vehicles.Select(vehicle => vehicle.Plate));
        VehicleResultOutput motoResult = summary.Vehicles[2];
        Assert.Equal(VehicleUse.Personal, motoResult.Use);
        Assert.Equal(MonthlyResultKind.None, motoResult.Result.Kind);
        Assert.Equal(ServiceType.Private, motoResult.Service);
        Assert.All(summary.Vehicles, vehicle => Assert.Equal("Bogotá", vehicle.MunicipalityName));
        Assert.Equal(["fuel", "operation", "other"], summary.ByCategory.Select(category => category.Code));
        Assert.Equal(400_000m, summary.ByCategory[0].Amount);
    }

    [Fact]
    public async Task Summary_AQuotaTheUserPays_CountsInTheCategoryOfItsConcept()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Summary_AQuotaTheUserPays_CountsInTheCategoryOfItsConcept));
        Vehicle taxi = await scenario.AddVehicleAsync("WPQ123", VehicleType.Taxi, ServiceType.Public, Modality.Taxi);
        await scenario.AddOutgoingMonthlyQuotaAsync(taxi.Id, scenario.OperationConceptId, 180_000m);

        Result<DashboardSummaryOutput> result = await scenario.SummaryAsync(null);

        Assert.True(result.IsSuccess);
        Assert.Equal(180_000m, result.Value!.Spent);
        Assert.Equal("operation", Assert.Single(result.Value.ByCategory).Code);
    }

    [Fact]
    public async Task Summary_ShowsTheCoverPhotoOfEachVehicle_AndNoneWithoutPhotos()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Summary_ShowsTheCoverPhotoOfEachVehicle_AndNoneWithoutPhotos));
        Vehicle taxi = await scenario.AddVehicleAsync("WPQ123", VehicleType.Taxi, ServiceType.Public, Modality.Taxi);
        await scenario.AddVehicleAsync("ABC12D", VehicleType.Motorcycle, ServiceType.Private, Modality.PersonalUse);
        await scenario.AddPhotoAsync(taxi.Id, 0, false);
        VehiclePhoto coverPhoto = await scenario.AddPhotoAsync(taxi.Id, 1, true);

        Result<DashboardSummaryOutput> result = await scenario.SummaryAsync(null);

        VehicleResultOutput withPhotos = result.Value!.Vehicles.Single(vehicle => vehicle.Plate == "WPQ123");
        VehicleResultOutput withoutPhotos = result.Value.Vehicles.Single(vehicle => vehicle.Plate == "ABC12D");
        Assert.Equal(coverPhoto.Id, withPhotos.CoverPhotoId);
        Assert.Null(withoutPhotos.CoverPhotoId);
    }

    [Fact]
    public async Task Summary_AWrongMonth_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Summary_AWrongMonth_Fails));

        Result<DashboardSummaryOutput> result = await scenario.SummaryAsync("2026-13");

        Assert.Equal("dashboard.invalid_month", result.Error!.Code);
    }

    [Fact]
    public async Task Upcoming_ByDefault_ShowsOverdueAndDueSoonOnly_MostUrgentFirst_WithCountsAndBadge()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Upcoming_ByDefault_ShowsOverdueAndDueSoonOnly_MostUrgentFirst_WithCountsAndBadge));
        Vehicle taxi = await scenario.AddVehicleAsync("WPQ123", VehicleType.Taxi, ServiceType.Public, Modality.Taxi);
        await scenario.AddSoatAsync(taxi.Id, scenario.Today.AddDays(-3));
        await scenario.AddIncomingMonthlyQuotaAsync(taxi.Id, 250_000m);

        Result<UpcomingOutput> byDefault = await scenario.UpcomingAsync(new ListUpcomingInput(null, null, null));
        Result<UpcomingOutput> everything = await scenario.UpcomingAsync(new ListUpcomingInput("overdue,soon,ok", null, null));

        UpcomingOutput upcoming = byDefault.Value!;
        Assert.DoesNotContain(upcoming.Items, item => item.Status == ObligationStatus.UpToDate);
        Assert.Contains(upcoming.Items, item => item.ObligationType == ObligationType.Soat && item.Status == ObligationStatus.Overdue);
        Assert.Contains(upcoming.Items, item => item.Kind == UpcomingKind.Quota && item.Status == ObligationStatus.Overdue && item.Amount == 250_000m);
        Assert.All(upcoming.Items, item => Assert.Equal(("Bogotá", ServiceType.Public), (item.MunicipalityName, item.Service)));
        List<ObligationStatus> statuses = upcoming.Items.Select(item => item.Status).ToList();
        Assert.Equal(statuses.Order(), statuses);
        Assert.Equal(upcoming.Items.Count, upcoming.ByStatus.Overdue + upcoming.ByStatus.DueSoon);
        Assert.Equal(upcoming.Items.Count, upcoming.Badge);
        Assert.True(everything.Value!.Items.Count >= upcoming.Items.Count);
        Assert.Equal(upcoming.Badge, everything.Value.Badge);
    }

    [Fact]
    public async Task Upcoming_AnUnknownFilterOrAnotherUsersVehicle_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Upcoming_AnUnknownFilterOrAnotherUsersVehicle_Fails));

        Result<UpcomingOutput> badStatus = await scenario.UpcomingAsync(new ListUpcomingInput("late", null, null));
        Result<UpcomingOutput> badKind = await scenario.UpcomingAsync(new ListUpcomingInput(null, "taxes", null));
        Result<UpcomingOutput> foreign = await scenario.UpcomingAsync(new ListUpcomingInput(null, null, Guid.NewGuid()));

        Assert.Equal("upcoming.invalid_filter", badStatus.Error!.Code);
        Assert.Equal("upcoming.invalid_filter", badKind.Error!.Code);
        Assert.Equal(ErrorType.NotFound, foreign.Error!.Type);
    }

    [Theory]
    [InlineData(15, true)]
    [InlineData(10, false)]
    public async Task Upcoming_ASoatDueIn12Days_IsDueSoonOnlyWithinTheAlertDays(int alertLeadDays, bool isShown)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Upcoming_ASoatDueIn12Days_IsDueSoonOnlyWithinTheAlertDays) + alertLeadDays);
        Vehicle taxi = await scenario.AddVehicleAsync("WPQ123", VehicleType.Taxi, ServiceType.Public, Modality.Taxi);
        await scenario.AddSoatAsync(taxi.Id, scenario.Today.AddDays(12));
        await scenario.SetAlertLeadDaysAsync(alertLeadDays);

        Result<UpcomingOutput> result = await scenario.UpcomingAsync(new ListUpcomingInput(null, "obligation", taxi.Id));

        bool hasSoat = result.Value!.Items.Any(item => item.ObligationType == ObligationType.Soat);
        Assert.Equal(isShown, hasSoat);
    }

    [Fact]
    public async Task Tip_ADismissedTip_DoesNotComeBack()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Tip_ADismissedTip_DoesNotComeBack));
        Vehicle moto = await scenario.AddVehicleAsync("ABC12D", VehicleType.Motorcycle, ServiceType.Private, Modality.PersonalUse);
        await scenario.MarkNotInUserNameAsync(moto.Id);

        TipsOutput before = await scenario.TipAsync();
        Result firstDismiss = await scenario.DismissAsync(before.Tip!.Key);
        Result secondDismiss = await scenario.DismissAsync(before.Tip.Key);
        TipsOutput after = await scenario.TipAsync();
        Result badKey = await scenario.DismissAsync(" ");

        Assert.Equal(TipKind.NotInUserName, before.Tip.Kind);
        Assert.Equal($"not-in-name:{moto.Id}", before.Tip.Key);
        Assert.True(firstDismiss.IsSuccess);
        Assert.True(secondDismiss.IsSuccess);
        Assert.Null(after.Tip);
        Assert.Equal("tip.invalid_key", badKey.Error!.Code);
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid municipalityId, Guid driverId, Guid otherConceptId, Guid operationConceptId)
    {
        public DateOnly Today { get; } = BogotaClock.Today();

        public Guid OtherConceptId { get; } = otherConceptId;

        public Guid OperationConceptId { get; } = operationConceptId;

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "11", Name = "Bogotá" };
            Municipality municipality = new() { DaneCode = "11001", Name = "Bogotá", NormalizedName = "BOGOTA", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            Person driver = new() { UserId = user.Id, FullName = "Carlos" };
            ExpenseCategory fuel = new() { Code = "fuel", Name = "Combustible" };
            ExpenseCategory operation = new() { Code = "operation", Name = "Operación" };
            ExpenseCategory other = new() { Code = "other", Name = "Otros" };
            ExpenseConcept operationConcept = new() { Category = operation, Code = "parking", Name = "Parqueadero" };
            ExpenseConcept otherConcept = new() { Category = other, Code = "other", Name = "Otro" };
            context.AddRange(municipality, user, driver, fuel, operationConcept, otherConcept);
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, municipality.Id, driver.Id, otherConcept.Id, operationConcept.Id);
        }

        public async Task<Vehicle> AddVehicleAsync(string plate, VehicleType type, ServiceType service, Modality modality)
        {
            Vehicle vehicle = new()
            {
                UserId = userId,
                Plate = plate,
                Type = type,
                RuntClass = "AUTOMOVIL",
                Service = service,
                MakeName = "Marca",
                LineName = "Línea " + plate,
                Year = 2020,
                RegistrationMunicipalityId = municipalityId
            };
            context.Add(vehicle);
            context.Add(new VehicleModality { VehicleId = vehicle.Id, Modality = modality, Details = new ModalityDetails(), ValidFrom = Today.AddMonths(-1) });
            await context.SaveChangesAsync();

            return vehicle;
        }

        public async Task<VehiclePhoto> AddPhotoAsync(Guid vehicleId, int sortOrder, bool isCover)
        {
            VehiclePhoto photo = new() { VehicleId = vehicleId, SortOrder = sortOrder, IsCover = isCover };
            context.Add(photo);
            await context.SaveChangesAsync();

            return photo;
        }

        public async Task AddFuelAsync(Guid vehicleId, decimal amount)
        {
            context.Add(new FuelLog { VehicleId = vehicleId, Date = Today, Km = 10_000, Amount = amount, Quantity = 10m, Unit = FuelUnit.Gallon });
            await context.SaveChangesAsync();
        }

        public async Task AddExpenseAsync(Guid vehicleId, Guid conceptId, decimal amount)
        {
            context.Add(new Expense { VehicleId = vehicleId, ConceptId = conceptId, Amount = amount, Date = Today });
            await context.SaveChangesAsync();
        }

        public async Task AddIncomeAsync(Guid vehicleId, decimal amount)
        {
            context.Add(new Income { VehicleId = vehicleId, Type = IncomeType.Takings, Amount = amount, Date = Today });
            await context.SaveChangesAsync();
        }

        public async Task AddIncomingMonthlyQuotaAsync(Guid vehicleId, decimal amount)
        {
            FixedQuota quota = new()
            {
                VehicleId = vehicleId,
                Direction = QuotaDirection.Incoming,
                PersonId = driverId,
                Amount = amount,
                Frequency = QuotaFrequency.Monthly,
                StartDate = Today.AddDays(-1),
                Status = QuotaStatus.Active
            };
            context.Add(quota);
            context.Add(new FixedQuotaEntry { FixedQuotaId = quota.Id, Date = Today.AddDays(-1), Type = QuotaEntryType.NotPaid });
            await context.SaveChangesAsync();
        }

        public async Task AddOutgoingMonthlyQuotaAsync(Guid vehicleId, Guid conceptId, decimal amount)
        {
            context.Add(new FixedQuota
            {
                VehicleId = vehicleId,
                Direction = QuotaDirection.Outgoing,
                CounterpartyName = "Cootaxi",
                ExpenseConceptId = conceptId,
                Amount = amount,
                Frequency = QuotaFrequency.Monthly,
                StartDate = Today,
                Status = QuotaStatus.Active
            });
            await context.SaveChangesAsync();

            // The use case must read the category from the database, not from what this context already tracks.
            context.ChangeTracker.Clear();
        }

        public async Task AddSoatAsync(Guid vehicleId, DateOnly nextDueDate)
        {
            context.Add(new Obligation { VehicleId = vehicleId, Type = ObligationType.Soat, NextDueDate = nextDueDate });
            await context.SaveChangesAsync();
        }

        public async Task SetAlertLeadDaysAsync(int days)
        {
            User user = await context.Set<User>().FindAsync(userId) ?? throw new InvalidOperationException();
            user.AlertLeadDays = days;
            await context.SaveChangesAsync();
        }

        public async Task MarkNotInUserNameAsync(Guid vehicleId)
        {
            Vehicle vehicle = await context.Set<Vehicle>().FindAsync(vehicleId) ?? throw new InvalidOperationException();
            vehicle.IsInUserName = false;
            await context.SaveChangesAsync();
        }

        public Task<Result<DashboardSummaryOutput>> SummaryAsync(string? month)
        {
            GetDashboardSummaryUseCase useCase = new(
                new DashboardVehicleReader(new Repository<Vehicle>(context)),
                TestReaders.CreateQuotaReader(context),
                TestReaders.CreateMoneyReader(context),
                new Repository<ExpenseCategory>(context));

            return useCase.ExecuteAsync(userId, month, CancellationToken.None);
        }

        public Task<Result<UpcomingOutput>> UpcomingAsync(ListUpcomingInput input)
        {
            ListUpcomingUseCase useCase = new(new Repository<Vehicle>(context), TestReaders.CreateUpcomingReader(context));

            return useCase.ExecuteAsync(userId, input, CancellationToken.None);
        }

        public Task<TipsOutput> TipAsync()
        {
            GetTipUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<FuelLog>(context),
                new Repository<DismissedTip>(context),
                TestReaders.CreateUpcomingReader(context));

            return useCase.ExecuteAsync(userId, CancellationToken.None);
        }

        public Task<Result> DismissAsync(string key)
        {
            DismissTipUseCase useCase = new(new Repository<DismissedTip>(context), new UnitOfWork(context));

            return useCase.ExecuteAsync(userId, key, CancellationToken.None);
        }
    }
}
