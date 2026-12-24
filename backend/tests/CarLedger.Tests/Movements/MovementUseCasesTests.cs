using CarLedger.Application.Maintenance;
using CarLedger.Application.Movements;
using CarLedger.Application.Movements.UseCases.CreateExpense;
using CarLedger.Application.Movements.UseCases.CreateFuelLog;
using CarLedger.Application.Movements.UseCases.DeleteExpense;
using CarLedger.Application.Movements.UseCases.DeleteFuelLog;
using CarLedger.Application.Movements.UseCases.GetVehicleHistory;
using CarLedger.Application.Movements.UseCases.UpdateExpense;
using CarLedger.Application.Movements.UseCases.UpdateFuelLog;
using CarLedger.Application.Movements.Rules;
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
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Movements;

public class MovementUseCasesTests
{
    [Fact]
    public async Task FuelLog_WithKmLowerThanTheLastReading_IsARegression()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_WithKmLowerThanTheLastReading_IsARegression));
        await scenario.AddReadingAsync(50_000, Today().AddDays(-5));

        Result<FuelLogOutput> result = await scenario.CreateFuelLogAsync(Fuel(49_000));

        Assert.Equal("odometer.regression", result.Error!.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
        Assert.Contains("50.000", result.Error.Detail);
    }

    [Fact]
    public async Task FuelLog_DatedBeforeANewerReading_IsCheckedAgainstTheKmOfItsDate()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_DatedBeforeANewerReading_IsCheckedAgainstTheKmOfItsDate));
        await scenario.AddReadingAsync(40_000, Today().AddDays(-10));
        await scenario.AddReadingAsync(50_000, Today());

        Result<FuelLogOutput> result = await scenario.CreateFuelLogAsync(Fuel(45_000) with { Date = Today().AddDays(-3) });

        Assert.Null(result.Error);
    }

    [Fact]
    public async Task FuelLog_SavesAReading_TakesTheMainDriver_AndCalculatesKmPerGallon()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_SavesAReading_TakesTheMainDriver_AndCalculatesKmPerGallon));
        Guid driverId = await scenario.AddMainDriverAsync("Carlos");
        await scenario.CreateFuelLogAsync(Fuel(10_000));

        Result<FuelLogOutput> second = await scenario.CreateFuelLogAsync(Fuel(10_400) with { Quantity = 10m, Amount = 160_000m });

        Assert.Null(second.Error);
        Assert.Equal(40m, second.Value!.KmPerUnit);
        Assert.Equal(driverId, second.Value.PersonId);
        Assert.Equal("Carlos", second.Value.PersonName);
        OdometerReading reading = await scenario.Context.Set<OdometerReading>()
            .OrderByDescending(saved => saved.Km)
            .FirstAsync();
        Assert.Equal(10_400, reading.Km);
        Assert.Equal(OdometerSource.FuelLog, reading.Source);
    }

    [Fact]
    public async Task FuelLog_WithWarnings_IsNotSavedUntilTheUserAccepts()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_WithWarnings_IsNotSavedUntilTheUserAccepts));
        CreateFuelLogInput expensive = Fuel(10_000) with { Amount = 600_000m, Quantity = 10m };

        Result<FuelLogOutput> first = await scenario.CreateFuelLogAsync(expensive);
        Result<FuelLogOutput> accepted = await scenario.CreateFuelLogAsync(expensive with { AcceptWarnings = true });

        Assert.Equal("movement.needs_confirmation", first.Error!.Code);
        Assert.Equal(ErrorType.Conflict, first.Error.Type);
        List<MovementWarning> warnings = Assert.IsType<List<MovementWarning>>(first.Error.Fields);
        Assert.Equal("fuel.price_out_of_range", Assert.Single(warnings).Code);
        Assert.Null(accepted.Error);
        Assert.Equal(1, await scenario.Context.Set<FuelLog>().CountAsync());
    }

    [Theory]
    [InlineData(0, 10, "movement.invalid_amount")]
    [InlineData(1500.5, 10, "movement.invalid_amount")]
    [InlineData(150_000, 0.05, "fuel_log.invalid_quantity")]
    [InlineData(150_000, 301, "fuel_log.invalid_quantity")]
    public async Task FuelLog_WithWrongAmountOrQuantity_Fails(double amount, double quantity, string expectedCode)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_WithWrongAmountOrQuantity_Fails) + expectedCode + amount + quantity);

        Result<FuelLogOutput> result = await scenario.CreateFuelLogAsync(
            Fuel(10_000) with { Amount = (decimal)amount, Quantity = (decimal)quantity });

        Assert.Equal(expectedCode, result.Error!.Code);
    }

    [Fact]
    public async Task FuelLog_Update_KeepsTheKm_LocksTheDate_AndDeleteHidesIt()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(FuelLog_Update_KeepsTheKm_LocksTheDate_AndDeleteHidesIt));
        FuelLogOutput saved = (await scenario.CreateFuelLogAsync(Fuel(10_000))).Value!;

        Result<FuelLogOutput> updated = await scenario.UpdateFuelLogAsync(saved.Id, new UpdateFuelLogInput(
            170_000m, 10m, FuelUnit.Gallon, false, null, " Terpel ", null, false));
        Result<FuelLogOutput> newDate = await scenario.UpdateFuelLogAsync(saved.Id, new UpdateFuelLogInput(
            170_000m, 10m, FuelUnit.Gallon, false, Today().AddDays(-1), null, null, false));
        Result deleted = await scenario.DeleteFuelLogAsync(saved.Id);

        Assert.Equal(170_000m, updated.Value!.Amount);
        Assert.Equal(10_000, updated.Value.Km);
        Assert.Equal("Terpel", updated.Value.Station);
        Assert.Equal("movement.date_locked", newDate.Error!.Code);
        Assert.Null(deleted.Error);
        Assert.Equal(0, await scenario.Context.Set<FuelLog>().CountAsync());
        Assert.Equal(1, await scenario.Context.Set<OdometerReading>().CountAsync());
    }

    [Fact]
    public async Task Expense_FuelConceptOrOtherWithoutDescription_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Expense_FuelConceptOrOtherWithoutDescription_Fails));

        Result<ExpenseOutput> fuel = await scenario.CreateExpenseAsync(Expense(scenario.FuelConceptId, 50_000m));
        Result<ExpenseOutput> other = await scenario.CreateExpenseAsync(Expense(scenario.OtherConceptId, 50_000m));
        Result<ExpenseOutput> otherWithText = await scenario.CreateExpenseAsync(
            Expense(scenario.OtherConceptId, 50_000m) with { Description = "Cambio de espejo" });

        Assert.Equal("expense.invalid_concept", fuel.Error!.Code);
        Assert.Equal("expense.description_required", other.Error!.Code);
        Assert.Null(otherWithText.Error);
        Assert.Equal("other", otherWithText.Value!.ConceptCode);
    }

    [Fact]
    public async Task Expense_FarAboveTheAverage_NeedsConfirmation()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Expense_FarAboveTheAverage_NeedsConfirmation));
        for (int index = 0; index < 3; index++)
        {
            await scenario.CreateExpenseAsync(Expense(scenario.TollsConceptId, 20_000m));
        }

        Result<ExpenseOutput> outlier = await scenario.CreateExpenseAsync(Expense(scenario.TollsConceptId, 500_000m));

        Assert.Equal("movement.needs_confirmation", outlier.Error!.Code);
    }

    [Fact]
    public async Task Expense_WithKm_SavesAReading_AndADocumentPaymentCannotBeChanged()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Expense_WithKm_SavesAReading_AndADocumentPaymentCannotBeChanged));
        Result<ExpenseOutput> withKm = await scenario.CreateExpenseAsync(Expense(scenario.TollsConceptId, 20_000m) with { Km = 12_000 });
        Guid paymentId = await scenario.AddDocumentPaymentAsync();

        Result<ExpenseOutput> edit = await scenario.UpdateExpenseAsync(paymentId, new UpdateExpenseInput(
            scenario.TollsConceptId, 1_000m, null, null, null, null, false));
        Result delete = await scenario.DeleteExpenseAsync(paymentId);

        Assert.Equal(12_000, withKm.Value!.Km);
        Assert.Equal(OdometerSource.Expense, (await scenario.Context.Set<OdometerReading>().SingleAsync()).Source);
        Assert.Equal("expense.from_document", edit.Error!.Code);
        Assert.Equal("expense.from_document", delete.Error!.Code);
    }

    [Fact]
    public async Task AnotherUsersVehicleOrPerson_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(AnotherUsersVehicleOrPerson_IsNotFound));

        Result<FuelLogOutput> foreignVehicle = await scenario.CreateFuelLogAsync(Fuel(10_000), scenario.OtherVehicleId);
        Result<FuelLogOutput> foreignPerson = await scenario.CreateFuelLogAsync(Fuel(10_000) with { PersonId = scenario.OtherPersonId });

        Assert.Equal("vehicle.not_found", foreignVehicle.Error!.Code);
        Assert.Equal("person.not_found", foreignPerson.Error!.Code);
    }

    [Fact]
    public async Task History_With60Movements_GivesPagesOf20NewestFirst_WithMonthTotals()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(History_With60Movements_GivesPagesOf20NewestFirst_WithMonthTotals));
        DateOnly start = Today().AddDays(-59);
        for (int day = 0; day < 60; day++)
        {
            DateOnly date = start.AddDays(day);
            if (day % 2 == 0)
            {
                await scenario.CreateFuelLogAsync(Fuel(10_000 + (day * 100)) with { Date = date });
            }
            else
            {
                await scenario.CreateExpenseAsync(Expense(scenario.TollsConceptId, 20_000m) with { Date = date });
            }
        }

        HistoryOutput first = (await scenario.HistoryAsync(HistoryFilter.All, 1)).Value!;
        HistoryOutput third = (await scenario.HistoryAsync(HistoryFilter.All, 3)).Value!;
        HistoryOutput fuelOnly = (await scenario.HistoryAsync(HistoryFilter.Fuel, 1)).Value!;

        Assert.Equal(60, first.Total);
        Assert.Equal(20, first.Items.Count);
        Assert.Equal(Today(), first.Items[0].Date);
        Assert.Equal(first.Items.Select(item => item.Date).OrderByDescending(date => date), first.Items.Select(item => item.Date));
        Assert.Equal(start, third.Items[^1].Date);
        Assert.Equal(30, fuelOnly.Total);
        Assert.All(fuelOnly.Items, item => Assert.Equal(HistoryItemKind.FuelLog, item.Kind));
        HistoryMonthOutput newestMonth = first.Months[0];
        Assert.Equal((Today().Year, Today().Month), (newestMonth.Year, newestMonth.Month));
        Assert.True(newestMonth.Spent > 0);
    }

    [Fact]
    public async Task History_DocumentsFilter_ListsOnlyDocumentExpenses()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(History_DocumentsFilter_ListsOnlyDocumentExpenses));
        await scenario.CreateExpenseAsync(Expense(scenario.TollsConceptId, 20_000m));
        Guid paymentId = await scenario.AddDocumentPaymentAsync();

        HistoryOutput documents = (await scenario.HistoryAsync(HistoryFilter.Documents, 1)).Value!;
        HistoryOutput incomes = (await scenario.HistoryAsync(HistoryFilter.Income, 1)).Value!;

        HistoryItemOutput item = Assert.Single(documents.Items);
        Assert.Equal(paymentId, item.Id);
        Assert.True(item.Expense!.IsFromDocument);
        Assert.Empty(incomes.Items);
    }

    private static DateOnly Today()
    {
        return BogotaClock.Today();
    }

    private static CreateFuelLogInput Fuel(int km)
    {
        CreateFuelLogInput input = new(150_000m, 10m, FuelUnit.Gallon, km, null, null, null, null, false);

        return input;
    }

    private static CreateExpenseInput Expense(Guid conceptId, decimal amount)
    {
        CreateExpenseInput input = new(conceptId, amount, null, null, null, null, null, false);

        return input;
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId)
    {
        public TestDbContext Context { get; } = context;

        public Guid FuelConceptId { get; private set; }

        public Guid TollsConceptId { get; private set; }

        public Guid OtherConceptId { get; private set; }

        public Guid SoatConceptId { get; private set; }

        public Guid OtherVehicleId { get; private set; }

        public Guid OtherPersonId { get; private set; }

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "11", Name = "Bogotá" };
            Municipality municipality = new() { DaneCode = "11001", Name = "Bogotá", NormalizedName = "BOGOTA", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            User otherUser = new() { ClerkUserId = "other_" + name, AlertLeadDays = 15 };
            context.Add(municipality);
            context.AddRange(user, otherUser);
            Vehicle vehicle = NewVehicle(user.Id, municipality.Id, "ABC123");
            Vehicle otherVehicle = NewVehicle(otherUser.Id, municipality.Id, "XYZ987");
            context.AddRange(vehicle, otherVehicle);
            Person otherPerson = new() { UserId = otherUser.Id, FullName = "Ajeno" };
            context.Add(otherPerson);

            ExpenseCategory documents = new() { Code = "documents_and_taxes", Name = "Documentos e impuestos", SortOrder = 1 };
            ExpenseCategory fuel = new() { Code = "fuel", Name = "Combustible", SortOrder = 2 };
            ExpenseCategory operation = new() { Code = "operation", Name = "Operación", SortOrder = 3 };
            ExpenseCategory others = new() { Code = "others", Name = "Otros", SortOrder = 4 };
            ExpenseConcept soat = new() { Category = documents, Code = "soat", Name = "SOAT" };
            ExpenseConcept fuelConcept = new() { Category = fuel, Code = "fuel", Name = "Combustible", IsUserSelectable = false };
            ExpenseConcept tolls = new() { Category = operation, Code = "tolls", Name = "Peajes" };
            ExpenseConcept other = new() { Category = others, Code = "other", Name = "Otro gasto", RequiresDescription = true };
            context.AddRange(soat, fuelConcept, tolls, other);
            await context.SaveChangesAsync();

            Scenario scenario = new(context, user.Id, vehicle.Id)
            {
                FuelConceptId = fuelConcept.Id,
                TollsConceptId = tolls.Id,
                OtherConceptId = other.Id,
                SoatConceptId = soat.Id,
                OtherVehicleId = otherVehicle.Id,
                OtherPersonId = otherPerson.Id
            };

            return scenario;
        }

        public async Task AddReadingAsync(int km, DateOnly date)
        {
            Context.Add(new OdometerReading { VehicleId = vehicleId, Km = km, ReadingDate = date, Source = OdometerSource.Manual });
            await Context.SaveChangesAsync();
        }

        public async Task<Guid> AddMainDriverAsync(string fullName)
        {
            Person person = new() { UserId = userId, FullName = fullName };
            Context.Add(person);
            Context.Add(new DriverAssignment
            {
                VehicleId = vehicleId,
                PersonId = person.Id,
                Role = AssignmentRole.MainDriver,
                ValidFrom = Today().AddDays(-30)
            });
            await Context.SaveChangesAsync();

            return person.Id;
        }

        public async Task<Guid> AddDocumentPaymentAsync()
        {
            Expense payment = new()
            {
                VehicleId = vehicleId,
                ConceptId = SoatConceptId,
                Amount = 447_300m,
                Date = Today(),
                RuleId = "soat"
            };
            Context.Add(payment);
            await Context.SaveChangesAsync();

            return payment.Id;
        }

        public Task<Result<FuelLogOutput>> CreateFuelLogAsync(CreateFuelLogInput input, Guid? onVehicleId = null)
        {
            CreateFuelLogUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<FuelLog>(Context),
                new Repository<OdometerReading>(Context),
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new UnitOfWork(Context),
                FuelReader(),
                TestRules.Vehicle,
                TestRules.MovementWarnings);

            return useCase.ExecuteAsync(userId, onVehicleId ?? vehicleId, input, CancellationToken.None);
        }

        public Task<Result<FuelLogOutput>> UpdateFuelLogAsync(Guid fuelLogId, UpdateFuelLogInput input)
        {
            UpdateFuelLogUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<FuelLog>(Context),
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new UnitOfWork(Context),
                FuelReader(),
                TestRules.Vehicle,
                TestRules.MovementWarnings);

            return useCase.ExecuteAsync(userId, vehicleId, fuelLogId, input, CancellationToken.None);
        }

        public Task<Result> DeleteFuelLogAsync(Guid fuelLogId)
        {
            DeleteFuelLogUseCase useCase = new(new Repository<Vehicle>(Context), new Repository<FuelLog>(Context), new UnitOfWork(Context));

            return useCase.ExecuteAsync(userId, vehicleId, fuelLogId, CancellationToken.None);
        }

        public Task<Result<ExpenseOutput>> CreateExpenseAsync(CreateExpenseInput input)
        {
            CreateExpenseUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<Expense>(Context),
                new Repository<ExpenseConcept>(Context),
                new Repository<OdometerReading>(Context),
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new UnitOfWork(Context),
                ExpenseReader(),
                TestRules.MovementWarnings);

            return useCase.ExecuteAsync(userId, vehicleId, input, CancellationToken.None);
        }

        public Task<Result<ExpenseOutput>> UpdateExpenseAsync(Guid expenseId, UpdateExpenseInput input)
        {
            UpdateExpenseUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<Expense>(Context),
                new Repository<ExpenseConcept>(Context),
                new Repository<Person>(Context),
                new Repository<DriverAssignment>(Context),
                new UnitOfWork(Context),
                ExpenseReader(),
                TestRules.MovementWarnings);

            return useCase.ExecuteAsync(userId, vehicleId, expenseId, input, CancellationToken.None);
        }

        public Task<Result> DeleteExpenseAsync(Guid expenseId)
        {
            DeleteExpenseUseCase useCase = new(new Repository<Vehicle>(Context), new Repository<Expense>(Context), new UnitOfWork(Context));

            return useCase.ExecuteAsync(userId, vehicleId, expenseId, CancellationToken.None);
        }

        public Task<Result<HistoryOutput>> HistoryAsync(HistoryFilter filter, int page)
        {
            GetVehicleHistoryUseCase useCase = new(
                new Repository<Vehicle>(Context),
                new Repository<FuelLog>(Context),
                new Repository<Expense>(Context),
                new Repository<Income>(Context),
                new Repository<FixedQuotaEntry>(Context),
                new Repository<MaintenanceRecord>(Context),
                FuelReader(),
                ExpenseReader(),
                new IncomeReader(new Repository<Income>(Context)),
                new FixedQuotaReader(new Repository<FixedQuota>(Context), new Repository<FixedQuotaEntry>(Context)),
                new MaintenanceRecordReader(new Repository<MaintenanceRecord>(Context), new Repository<MaintenanceRecordItem>(Context), new Repository<Attachment>(Context)));

            return useCase.ExecuteAsync(userId, vehicleId, new GetVehicleHistoryInput(filter, page, 20), CancellationToken.None);
        }

        private FuelLogReader FuelReader()
        {
            FuelLogReader reader = new(new Repository<FuelLog>(Context), new Repository<Attachment>(Context));

            return reader;
        }

        private ExpenseReader ExpenseReader()
        {
            ExpenseReader reader = new(new Repository<Expense>(Context), new Repository<Attachment>(Context));

            return reader;
        }

        private static Vehicle NewVehicle(Guid ownerId, Guid municipalityId, string plate)
        {
            Vehicle vehicle = new()
            {
                UserId = ownerId,
                Plate = plate,
                Type = VehicleType.Car,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark",
                Year = 2020,
                RegistrationMunicipalityId = municipalityId
            };

            return vehicle;
        }
    }
}
