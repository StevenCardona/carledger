using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.AddOdometerReading;
using CarLedger.Application.Vehicles.UseCases.ListOdometerReadings;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Vehicles;

public class OdometerUseCasesTests
{
    [Fact]
    public async Task Add_ASameOrHigherReading_IsSavedAsManual()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_ASameOrHigherReading_IsSavedAsManual));

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(45500, null, false, null));

        Assert.Null(result.Error);
        Assert.Equal(OdometerSource.Manual, result.Value!.Source);
        Assert.False(result.Value.IsCorrection);
        Assert.Equal(2, await scenario.Context.Set<OdometerReading>().CountAsync());
    }

    [Fact]
    public async Task Add_ALowerReading_FailsWithRegression()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_ALowerReading_FailsWithRegression));

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(44000, null, false, null));

        Assert.Equal("odometer.regression", result.Error!.Code);
        Assert.Equal(1, await scenario.Context.Set<OdometerReading>().CountAsync());
    }

    [Fact]
    public async Task Add_ALowerReadingAsCorrectionWithReason_IsSavedAndFlagged()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_ALowerReadingAsCorrectionWithReason_IsSavedAndFlagged));

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(1200, null, true, "  Cambié el tablero  "));

        Assert.Null(result.Error);
        Assert.True(result.Value!.IsCorrection);
        Assert.Equal("Cambié el tablero", result.Value.Reason);
    }

    [Fact]
    public async Task Add_AfterACorrection_TheCorrectionIsTheReferenceForTheNextReading()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_AfterACorrection_TheCorrectionIsTheReferenceForTheNextReading));
        await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(1200, null, true, "Cambié el tablero"));

        Result<OdometerReadingOutput> next = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(1500, null, false, null));
        Result<OdometerReadingOutput> back = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(1100, null, false, null));

        Assert.Null(next.Error);
        Assert.Equal("odometer.regression", back.Error!.Code);
    }

    [Fact]
    public async Task Add_ACorrectionWithoutReason_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_ACorrectionWithoutReason_Fails));

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(1200, null, true, "  "));

        Assert.Equal("odometer.reason_required", result.Error!.Code);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3_000_001)]
    [InlineData(null)]
    public async Task Add_WithAnInvalidKm_Fails(int? km)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_WithAnInvalidKm_Fails) + km);

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(km, null, false, null));

        Assert.Equal("vehicle.invalid_km", result.Error!.Code);
    }

    [Fact]
    public async Task Add_WithAFutureDate_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Add_WithAFutureDate_Fails));
        DateOnly later = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(3);

        Result<OdometerReadingOutput> result = await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(46000, later, false, null));

        Assert.Equal("odometer.invalid_date", result.Error!.Code);
    }

    [Fact]
    public async Task AddAndList_WhenTheVehicleIsAnotherUsers_AreNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(AddAndList_WhenTheVehicleIsAnotherUsers_AreNotFound));
        Guid stranger = Guid.CreateVersion7();

        Result<OdometerReadingOutput> add = await scenario.AddAsync(stranger, new AddOdometerReadingInput(46000, null, false, null));
        Result<PagedOutput<OdometerReadingOutput>> list = await scenario.ListAsync(stranger);

        Assert.Equal("vehicle.not_found", add.Error!.Code);
        Assert.Equal("vehicle.not_found", list.Error!.Code);
    }

    [Fact]
    public async Task List_ReturnsTheReadingsNewestFirst()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_ReturnsTheReadingsNewestFirst));
        await scenario.AddAsync(scenario.UserId, new AddOdometerReadingInput(46000, null, false, null));

        Result<PagedOutput<OdometerReadingOutput>> result = await scenario.ListAsync(scenario.UserId);

        Assert.Equal(2, result.Value!.Total);
        Assert.Equal([46000, 45000], result.Value.Items.Select(reading => reading.Km).ToArray());
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId)
    {
        public TestDbContext Context { get; } = context;

        public Guid UserId { get; } = userId;

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name };
            context.Add(municipality);
            context.Add(user);
            Vehicle vehicle = new()
            {
                UserId = user.Id,
                Plate = "ABC123",
                Type = VehicleType.Car,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark GT",
                Year = 2019,
                RegistrationMunicipalityId = municipality.Id
            };
            context.Add(vehicle);
            context.Add(new OdometerReading
            {
                VehicleId = vehicle.Id,
                Km = 45000,
                ReadingDate = new DateOnly(2026, 1, 1),
                Source = OdometerSource.Initial
            });
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, vehicle.Id);
        }

        public Task<Result<OdometerReadingOutput>> AddAsync(Guid actorId, AddOdometerReadingInput input)
        {
            AddOdometerReadingUseCase useCase = new(
                new Repository<Vehicle>(Context), new Repository<OdometerReading>(Context), new UnitOfWork(Context));

            return useCase.ExecuteAsync(actorId, vehicleId, input, CancellationToken.None);
        }

        public Task<Result<PagedOutput<OdometerReadingOutput>>> ListAsync(Guid actorId)
        {
            ListOdometerReadingsUseCase useCase = new(new Repository<Vehicle>(Context), new Repository<OdometerReading>(Context));

            return useCase.ExecuteAsync(actorId, vehicleId, 1, 20, CancellationToken.None);
        }
    }
}
