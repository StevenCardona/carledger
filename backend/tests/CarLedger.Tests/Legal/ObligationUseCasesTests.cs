using CarLedger.Application.Legal;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Application.Legal.UseCases.ListObligations;
using CarLedger.Application.Legal.UseCases.RecordObligationPayment;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Shared.Time;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Legal;

public class ObligationUseCasesTests
{
    [Fact]
    public async Task List_APrivateCarInMedellin_ShowsItsDocumentsWithTheFirstRtmFromTheRegistrationDate()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_APrivateCarInMedellin_ShowsItsDocumentsWithTheFirstRtmFromTheRegistrationDate));

        Result<List<ObligationOutput>> result = await scenario.ListAsync(scenario.UserId);

        Assert.Null(result.Error);
        List<ObligationOutput> items = result.Value!;
        Assert.Equal([ObligationType.Soat, ObligationType.TechnicalInspection, ObligationType.VehicleTax], items.Select(item => item.Type));
        ObligationOutput rtm = items.Single(item => item.Type == ObligationType.TechnicalInspection);
        Assert.Equal(scenario.RegistrationDate.AddYears(5), rtm.NextDueDate);
        ObligationOutput soat = items.Single(item => item.Type == ObligationType.Soat);
        Assert.Equal(ObligationStatus.NoData, soat.Status);
        Assert.Null(soat.EstimatedAnnualAmount);
    }

    [Fact]
    public async Task List_AnotherUsersVehicle_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_AnotherUsersVehicle_IsNotFound));

        Result<List<ObligationOutput>> result = await scenario.ListAsync(Guid.NewGuid());

        Assert.Equal("vehicle.not_found", result.Error!.Code);
    }

    [Fact]
    public async Task Pay_ASoat_CreatesTheExpenseMovesTheDueDateAndFeedsTheMonthlyCost()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Pay_ASoat_CreatesTheExpenseMovesTheDueDateAndFeedsTheMonthlyCost));
        DateOnly paidOn = BogotaClock.Today().AddDays(-3);

        Result<ObligationOutput> result = await scenario.PayAsync(ObligationType.Soat, new RecordObligationPaymentInput(447_300m, paidOn, null));

        Assert.Null(result.Error);
        Assert.Equal(paidOn.AddMonths(12), result.Value!.NextDueDate);
        Assert.Equal(ObligationStatus.UpToDate, result.Value.Status);
        Expense expense = await scenario.Context.Set<Expense>().Include(saved => saved.Concept).SingleAsync();
        Assert.Equal("soat", expense.Concept!.Code);
        Assert.Equal(447_300m, expense.Amount);
        Assert.Equal("national.soat", expense.RuleId);

        Result<List<ObligationOutput>> list = await scenario.ListAsync(scenario.UserId);
        Assert.Equal(447_300m, list.Value!.Single(item => item.Type == ObligationType.Soat).LastPaidAmount);
        decimal? monthlyCost = await scenario.MonthlyCostAsync();
        Assert.Equal(37_000m, monthlyCost);
    }

    [Fact]
    public async Task Pay_TwiceTheSameDocument_KeepsOneRecordWithTheLastPayment()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Pay_TwiceTheSameDocument_KeepsOneRecordWithTheLastPayment));
        DateOnly today = BogotaClock.Today();
        await scenario.PayAsync(ObligationType.Soat, new RecordObligationPaymentInput(400_000m, today.AddMonths(-11), null));

        Result<ObligationOutput> result = await scenario.PayAsync(ObligationType.Soat, new RecordObligationPaymentInput(450_000m, today, today.AddMonths(12)));

        Assert.Equal(today.AddMonths(12), result.Value!.NextDueDate);
        Assert.Equal(1, await scenario.Context.Set<Obligation>().CountAsync());
        Assert.Equal(2, await scenario.Context.Set<Expense>().CountAsync());
    }

    [Fact]
    public async Task Pay_ADocumentThatDoesNotApply_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Pay_ADocumentThatDoesNotApply_IsNotFound));

        Result<ObligationOutput> result = await scenario.PayAsync(
            ObligationType.OperationCard, new RecordObligationPaymentInput(100_000m, BogotaClock.Today(), null));

        Assert.Equal("obligation.not_applicable", result.Error!.Code);
    }

    [Theory]
    [InlineData(0, 0, null, "obligation.invalid_amount")]
    [InlineData(100_000, 1, null, "obligation.invalid_paid_on")]
    [InlineData(100_000, 0, 0, "obligation.invalid_valid_until")]
    public async Task Pay_WithWrongData_Fails(int amount, int paidInDays, int? validInDays, string expectedCode)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Pay_WithWrongData_Fails) + expectedCode);
        DateOnly today = BogotaClock.Today();
        DateOnly? validUntil = validInDays is null ? null : today.AddDays(validInDays.Value);

        Result<ObligationOutput> result = await scenario.PayAsync(
            ObligationType.Soat, new RecordObligationPaymentInput(amount, today.AddDays(paidInDays), validUntil));

        Assert.Equal(expectedCode, result.Error!.Code);
        Assert.Equal(0, await scenario.Context.Set<Expense>().CountAsync());
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId, DateOnly registrationDate)
    {
        public TestDbContext Context { get; } = context;

        public Guid UserId { get; } = userId;

        public DateOnly RegistrationDate { get; } = registrationDate;

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name, AlertLeadDays = 15 };
            ExpenseCategory category = new() { Code = "documents_and_taxes", Name = "Documentos e impuestos" };
            context.Add(new ExpenseConcept { Code = "soat", Name = "SOAT", Category = category });
            context.Add(municipality);
            context.Add(user);
            DateOnly registrationDate = new(2024, 3, 15);
            Vehicle vehicle = new()
            {
                UserId = user.Id,
                Plate = "ABC123",
                Type = VehicleType.Car,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark GT",
                Year = 2024,
                RegistrationDate = registrationDate,
                RegistrationMunicipalityId = municipality.Id
            };
            context.Add(vehicle);
            context.Add(new VehicleModality { VehicleId = vehicle.Id, Modality = Modality.PersonalUse, ValidFrom = registrationDate });
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, vehicle.Id, registrationDate);
        }

        public Task<Result<List<ObligationOutput>>> ListAsync(Guid actorId)
        {
            ListObligationsUseCase useCase = new(TestRules.CreateObligationsReader(Context), new Repository<User>(Context));

            return useCase.ExecuteAsync(actorId, vehicleId, CancellationToken.None);
        }

        public Task<Result<ObligationOutput>> PayAsync(ObligationType type, RecordObligationPaymentInput input)
        {
            RecordObligationPaymentUseCase useCase = new(
                TestRules.CreateObligationsReader(Context),
                new Repository<User>(Context),
                new Repository<ExpenseConcept>(Context),
                new Repository<Expense>(Context),
                new Repository<Obligation>(Context),
                new UnitOfWork(Context));

            return useCase.ExecuteAsync(UserId, vehicleId, type, input, CancellationToken.None);
        }

        public async Task<decimal?> MonthlyCostAsync()
        {
            DateOnly today = BogotaClock.Today();
            VehicleObligations? obligations = await TestRules.CreateObligationsReader(Context).ReadAsync(UserId, vehicleId, today, CancellationToken.None);
            List<LegalCostItem> items = obligations!.Items
                .Select(item => new LegalCostItem(item.Rule, item.Record?.LastPaidOn, item.Record?.LastPaidAmount))
                .ToList();
            decimal? monthlyCost = CalculateLegalMonthlyCost.Calculate(items, today);

            return monthlyCost;
        }
    }
}
