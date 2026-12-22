using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.ChangeModality;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Vehicles;

/// <summary>
/// The in-memory database cannot read the modality JSON, so a successful change (which reads the current modality) is
/// checked against the running API; here the refusals that happen before it are covered.
/// </summary>
public class ChangeModalityUseCaseTests
{
    private static readonly VehicleRules Rules = VehicleRulesLoader.Load(Path.Combine(AppContext.BaseDirectory, "rules", "vehicle-types.json"));

    [Fact]
    public async Task Change_WhenTheVehicleIsAnotherUsers_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Change_WhenTheVehicleIsAnotherUsers_IsNotFound));

        Result<VehicleDetailOutput> result = await scenario.ChangeAsync(Guid.CreateVersion7(), new ChangeModalityInput(Modality.RideHailing, null, null));

        Assert.Equal("vehicle.not_found", result.Error!.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(Modality.Taxi)]
    public async Task Change_WhenTheModalityDoesNotFitTheVehicle_Fails(Modality? modality)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Change_WhenTheModalityDoesNotFitTheVehicle_Fails) + modality);

        Result<VehicleDetailOutput> result = await scenario.ChangeAsync(scenario.UserId, new ChangeModalityInput(modality, null, null));

        Assert.Equal("vehicle.modality_not_allowed", result.Error!.Code);
    }

    [Fact]
    public async Task Change_WhenTheDateIsInTheFuture_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Change_WhenTheDateIsInTheFuture_Fails));
        DateOnly tomorrow = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(2);

        Result<VehicleDetailOutput> result = await scenario.ChangeAsync(scenario.UserId, new ChangeModalityInput(Modality.RideHailing, null, tomorrow));

        Assert.Equal("vehicle.invalid_modality_date", result.Error!.Code);
    }

    private sealed class Scenario(TestDbContext context, Guid userId, Guid vehicleId)
    {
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
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, vehicle.Id);
        }

        public Task<Result<VehicleDetailOutput>> ChangeAsync(Guid actorId, ChangeModalityInput input)
        {
            GetVehicleUseCase getVehicle = new(
                new Repository<Vehicle>(context), new Repository<VehicleModality>(context), new Repository<OdometerReading>(context), new DepreciationRules(),
                TestRules.CreateObligationsReader(context),
                new Repository<DriverAssignment>(context));
            ChangeModalityUseCase useCase = new(
                Rules, new Repository<Vehicle>(context), new Repository<VehicleModality>(context), new UnitOfWork(context), getVehicle);

            return useCase.ExecuteAsync(actorId, vehicleId, input, CancellationToken.None);
        }
    }
}
