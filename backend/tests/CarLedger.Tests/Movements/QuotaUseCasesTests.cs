using CarLedger.Application.Maintenance;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.AddQuotaEntry;
using CarLedger.Application.Movements.UseCases.ChangeFixedQuota;
using CarLedger.Application.Movements.UseCases.CreateFixedQuota;
using CarLedger.Application.Movements.UseCases.CreateIncome;
using CarLedger.Application.Movements.UseCases.GetPersonQuotaSummary;
using CarLedger.Application.Movements.UseCases.GetVehicleHistory;
using CarLedger.Application.People;
using CarLedger.Application.People.UseCases.InactivatePerson;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Maintenance;
using CarLedger.Models.Movements;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Movements;

public class QuotaUseCasesTests
{
    private const WeekDays EveryDay = WeekDays.Monday | WeekDays.Tuesday | WeekDays.Wednesday | WeekDays.Thursday
        | WeekDays.Friday | WeekDays.Saturday | WeekDays.Sunday;

    [Fact]
    public async Task Create_IncomingWithoutPerson_OrOutgoingWithoutConcept_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_IncomingWithoutPerson_OrOutgoingWithoutConcept_Fails));

        Result<FixedQuotaOutput> incoming = await scenario.CreateQuotaAsync(Daily(null));
        Result<FixedQuotaOutput> outgoing = await scenario.CreateQuotaAsync(
            Daily(null) with { Direction = QuotaDirection.Outgoing, CounterpartyName = "Cootaxi" });

        Assert.Equal("quota.person_required", incoming.Error!.Code);
        Assert.Equal("quota.concept_required", outgoing.Error!.Code);
    }

    [Fact]
    public async Task NotPaidRange_OwesEachDay_TwiceIsAConflict_AndForgivingWithoutAmountClearsIt()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(NotPaidRange_OwesEachDay_TwiceIsAConflict_AndForgivingWithoutAmountClearsIt));
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = Today().AddDays(-9) })).Value!;

        Result<FixedQuotaOutput> notPaid = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.NotPaid, Today().AddDays(-3), Today().AddDays(-2), null, "Taller"));
        Result<FixedQuotaOutput> again = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.NotApplicable, Today().AddDays(-2), null, null, null));
        Result<FixedQuotaOutput> tooMuch = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.DebtPayment, Today(), null, 500_000m, null));
        Result<FixedQuotaOutput> forgiven = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.Forgiveness, Today(), null, null, null));

        Assert.Equal(180_000m, notPaid.Value!.Balance);
        Assert.Equal(2, notPaid.Value.OwedDates.Count);
        Assert.Equal("quota.entry_exists", again.Error!.Code);
        Assert.Equal("quota.payment_exceeds_debt", tooMuch.Error!.Code);
        Assert.Equal(0, forgiven.Value!.Balance);
    }

    [Fact]
    public async Task PartialPayment_MustBeBelowTheQuota()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(PartialPayment_MustBeBelowTheQuota));
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = Today().AddDays(-2) })).Value!;

        Result<FixedQuotaOutput> tooMuch = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.PartialPayment, Today(), null, 90_000m, null));
        Result<FixedQuotaOutput> partial = await scenario.AddEntryAsync(
            quota.Id, new AddQuotaEntryInput(QuotaEntryType.PartialPayment, Today(), null, 60_000m, null));

        Assert.Equal("quota.invalid_partial", tooMuch.Error!.Code);
        Assert.Equal(30_000m, partial.Value!.Balance);
    }

    [Fact]
    public async Task ChangeAmount_PauseAndEnd_KeepTheHistory()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(ChangeAmount_PauseAndEnd_KeepTheHistory));
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = Today().AddDays(-9) })).Value!;

        Result<FixedQuotaOutput> changed = await scenario.ChangeAsync(quota.Id, FixedQuotaChange.ChangeAmount, new ChangeFixedQuotaInput(Today(), 100_000m));
        Result<FixedQuotaOutput> resumeNotPaused = await scenario.ChangeAsync(quota.Id, FixedQuotaChange.Resume, new ChangeFixedQuotaInput(null, null));
        Result<FixedQuotaOutput> paused = await scenario.ChangeAsync(quota.Id, FixedQuotaChange.Pause, new ChangeFixedQuotaInput(null, null));
        Result<FixedQuotaOutput> ended = await scenario.ChangeAsync(quota.Id, FixedQuotaChange.End, new ChangeFixedQuotaInput(null, null));
        Result<FixedQuotaOutput> afterEnd = await scenario.ChangeAsync(quota.Id, FixedQuotaChange.Pause, new ChangeFixedQuotaInput(null, null));

        Assert.Equal(90_000m, changed.Value!.StartingAmount);
        Assert.Equal(100_000m, changed.Value.CurrentAmount);
        Assert.Equal("quota.not_paused", resumeNotPaused.Error!.Code);
        Assert.Equal(QuotaStatus.Paused, paused.Value!.Status);
        Assert.Equal(QuotaStatus.Ended, ended.Value!.Status);
        Assert.Equal("quota.ended", afterEnd.Error!.Code);
    }

    [Fact]
    public async Task InactivatingThePerson_EndsTheQuota_AndTheDebtStays()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(InactivatingThePerson_EndsTheQuota_AndTheDebtStays));
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = Today().AddDays(-5) })).Value!;
        await scenario.AddEntryAsync(quota.Id, new AddQuotaEntryInput(QuotaEntryType.NotPaid, Today().AddDays(-1), null, null, null));

        await scenario.InactivateDriverAsync();
        PersonQuotaSummaryOutput summary = (await scenario.SummaryAsync(null)).Value!;

        FixedQuotaOutput endedQuota = Assert.Single(summary.Quotas);
        Assert.Equal(QuotaStatus.Ended, endedQuota.Status);
        Assert.Equal(90_000m, summary.OwesAmount);
        Assert.Equal([Today().AddDays(-1)], summary.OwedDates);
    }

    [Fact]
    public async Task PersonSummary_CountsQuotasDueAndMetInTheMonth()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(PersonSummary_CountsQuotasDueAndMetInTheMonth));
        DateOnly monthStart = new(Today().Year, Today().Month, 1);
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = monthStart })).Value!;
        await scenario.AddEntryAsync(quota.Id, new AddQuotaEntryInput(QuotaEntryType.NotPaid, monthStart, null, null, null));

        PersonQuotaSummaryOutput summary = (await scenario.SummaryAsync(null)).Value!;
        Result<PersonQuotaSummaryOutput> wrongMonth = await scenario.SummaryAsync("diciembre");

        int daysSoFar = Today().Day;
        Assert.Equal(daysSoFar, summary.QuotasDue);
        Assert.Equal(daysSoFar - 1, summary.QuotasMet);
        Assert.Equal((daysSoFar - 1) * 90_000m, summary.DeliveredAmount);
        Assert.Equal("person.invalid_month", wrongMonth.Error!.Code);
    }

    [Fact]
    public async Task History_ListsIncomesAndQuotaExceptions_AndTheMonthCountsAssumedQuotas()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(History_ListsIncomesAndQuotaExceptions_AndTheMonthCountsAssumedQuotas));
        await scenario.AddMainDriverAsync();
        DateOnly monthStart = new(Today().Year, Today().Month, 1);
        FixedQuotaOutput quota = (await scenario.CreateQuotaAsync(Daily(scenario.DriverId) with { StartDate = monthStart })).Value!;
        await scenario.AddEntryAsync(quota.Id, new AddQuotaEntryInput(QuotaEntryType.NotPaid, monthStart, null, null, null));
        Result<IncomeOutput> income = await scenario.CreateIncomeAsync(
            new CreateIncomeInput(IncomeType.Takings, 120_000m, null, null, null, null, null, null));

        HistoryOutput history = (await scenario.HistoryAsync(HistoryFilter.Income)).Value!;

        Assert.Equal(scenario.DriverId, income.Value!.PersonId);
        Assert.Equal(2, history.Total);
        Assert.Contains(history.Items, item => item.Kind == HistoryItemKind.Income);
        Assert.Contains(history.Items, item => item.Kind == HistoryItemKind.QuotaEntry && item.QuotaEntry!.Type == QuotaEntryType.NotPaid);
        HistoryMonthOutput month = history.Months[0];
        Assert.Equal(120_000m + ((Today().Day - 1) * 90_000m), month.Received);
    }

    [Fact]
    public async Task Income_RentalWithTheReturnBeforeTheStart_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Income_RentalWithTheReturnBeforeTheStart_Fails));

        Result<IncomeOutput> result = await scenario.CreateIncomeAsync(
            new CreateIncomeInput(IncomeType.Rental, 300_000m, null, Today(), Today().AddDays(-2), null, null, null));

        Assert.Equal("income.invalid_rental_dates", result.Error!.Code);
    }

    private static DateOnly Today()
    {
        return BogotaClock.Today();
    }

    private static CreateFixedQuotaInput Daily(Guid? personId)
    {
        CreateFixedQuotaInput input = new(QuotaDirection.Incoming, personId, null, null, 90_000m, QuotaFrequency.Daily, EveryDay, null, null, null);

        return input;
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId, Guid driverId)
    {
        public Guid DriverId { get; } = driverId;

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "11", Name = "Bogotá" };
            Municipality municipality = new() { DaneCode = "11001", Name = "Bogotá", NormalizedName = "BOGOTA", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            context.Add(municipality);
            context.Add(user);
            Vehicle taxi = new()
            {
                UserId = user.Id,
                Plate = "WPQ123",
                Type = VehicleType.Taxi,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Public,
                MakeName = "Hyundai",
                LineName = "Atos",
                Year = 2018,
                RegistrationMunicipalityId = municipality.Id
            };
            Person driver = new() { UserId = user.Id, FullName = "Carlos" };
            context.AddRange(taxi, driver);
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, taxi.Id, driver.Id);
        }

        public async Task AddMainDriverAsync()
        {
            context.Add(new DriverAssignment
            {
                VehicleId = vehicleId,
                PersonId = DriverId,
                Role = AssignmentRole.MainDriver,
                ValidFrom = Today().AddDays(-60)
            });
            await context.SaveChangesAsync();
        }

        public Task<Result<FixedQuotaOutput>> CreateQuotaAsync(CreateFixedQuotaInput input)
        {
            CreateFixedQuotaUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<FixedQuota>(context),
                new Repository<Person>(context),
                new Repository<ExpenseConcept>(context),
                new UnitOfWork(context),
                QuotaReader());

            return useCase.ExecuteAsync(userId, vehicleId, input, CancellationToken.None);
        }

        public Task<Result<FixedQuotaOutput>> AddEntryAsync(Guid quotaId, AddQuotaEntryInput input)
        {
            AddQuotaEntryUseCase useCase = new(new Repository<FixedQuotaEntry>(context), new UnitOfWork(context), QuotaReader());

            return useCase.ExecuteAsync(userId, quotaId, input, CancellationToken.None);
        }

        public Task<Result<FixedQuotaOutput>> ChangeAsync(Guid quotaId, FixedQuotaChange change, ChangeFixedQuotaInput input)
        {
            ChangeFixedQuotaUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<FixedQuota>(context),
                new Repository<FixedQuotaEntry>(context),
                new UnitOfWork(context),
                QuotaReader());

            return useCase.ExecuteAsync(userId, quotaId, change, input, CancellationToken.None);
        }

        public Task<Result<PersonDetailOutput>> InactivateDriverAsync()
        {
            PersonDetailReader detailReader = new(
                new Repository<Person>(context), new Repository<DriverAssignment>(context), new Repository<Document>(context), new Repository<User>(context));
            InactivatePersonUseCase useCase = new(
                new Repository<Person>(context),
                new Repository<DriverAssignment>(context),
                new Repository<FixedQuota>(context),
                new UnitOfWork(context),
                detailReader);

            return useCase.ExecuteAsync(userId, DriverId, CancellationToken.None);
        }

        public Task<Result<PersonQuotaSummaryOutput>> SummaryAsync(string? month)
        {
            GetPersonQuotaSummaryUseCase useCase = new(new Repository<Person>(context), QuotaReader());

            return useCase.ExecuteAsync(userId, DriverId, month, CancellationToken.None);
        }

        public Task<Result<IncomeOutput>> CreateIncomeAsync(CreateIncomeInput input)
        {
            CreateIncomeUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<Income>(context),
                new Repository<OdometerReading>(context),
                new Repository<Person>(context),
                new Repository<DriverAssignment>(context),
                new UnitOfWork(context),
                new IncomeReader(new Repository<Income>(context)));

            return useCase.ExecuteAsync(userId, vehicleId, input, CancellationToken.None);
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
                QuotaReader(),
                new MaintenanceRecordReader(new Repository<MaintenanceRecord>(context), new Repository<MaintenanceRecordItem>(context), new Repository<Attachment>(context)));

            return useCase.ExecuteAsync(userId, vehicleId, new GetVehicleHistoryInput(filter, 1, 20), CancellationToken.None);
        }

        private FixedQuotaReader QuotaReader()
        {
            FixedQuotaReader reader = new(new Repository<FixedQuota>(context), new Repository<FixedQuotaEntry>(context));

            return reader;
        }
    }
}
