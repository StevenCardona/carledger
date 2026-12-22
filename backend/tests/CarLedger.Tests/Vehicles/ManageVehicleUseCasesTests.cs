using System.Text.Json;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Application.Vehicles.UseCases.ListVehicles;
using CarLedger.Application.Vehicles.UseCases.UpdateVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Vehicles;

public class ManageVehicleUseCasesTests
{
    [Fact]
    public async Task List_ReturnsOnlyTheUsersActiveVehiclesWithTheirKmAndPhotos()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_ReturnsOnlyTheUsersActiveVehiclesWithTheirKmAndPhotos));

        PagedOutput<VehicleListItemOutput> output = await scenario.List(scenario.UserId, new ListVehiclesInput(null, null));

        VehicleListItemOutput item = Assert.Single(output.Items);
        Assert.Equal(1, output.Total);
        Assert.Equal("ABC123", item.Plate);
        Assert.Equal("Medellín", item.MunicipalityName);
        Assert.Equal(52000, item.CurrentKm);
        Assert.Equal(scenario.CoverPhotoId, item.CoverPhotoId);
        Assert.Single(item.PhotoIds);
    }

    [Fact]
    public async Task List_PagesAndFiltersByType()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(List_PagesAndFiltersByType));
        await scenario.AddVehicleAsync("DEF456", VehicleType.Motorcycle);

        PagedOutput<VehicleListItemOutput> firstPage = await scenario.List(scenario.UserId, new ListVehiclesInput(null, null, 1, 1));
        PagedOutput<VehicleListItemOutput> motorcycles = await scenario.List(scenario.UserId, new ListVehiclesInput(null, VehicleType.Motorcycle));

        Assert.Equal(2, firstPage.Total);
        Assert.Single(firstPage.Items);
        Assert.Equal("DEF456", Assert.Single(motorcycles.Items).Plate);
    }

    [Fact]
    public async Task GetAndUpdate_WhenTheVehicleIsAnotherUsers_AreNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(GetAndUpdate_WhenTheVehicleIsAnotherUsers_AreNotFound));
        Guid stranger = Guid.CreateVersion7();

        Result<VehicleDetailOutput> get = await scenario.Get(stranger, scenario.VehicleId);
        Result<VehicleDetailOutput> update = await scenario.Update(stranger, scenario.VehicleId, new UpdateVehicleInput(null, 1000m, null));

        Assert.Equal("vehicle.not_found", get.Error!.Code);
        Assert.Equal("vehicle.not_found", update.Error!.Code);
        PagedOutput<VehicleListItemOutput> list = await scenario.List(stranger, new ListVehiclesInput(null, null));
        Assert.Empty(list.Items);
    }

    [Theory]
    [InlineData("""{ "plate": "ZZZ999" }""")]
    [InlineData("""{ "year": 2018, "purchasePrice": 10 }""")]
    public async Task Update_WhenTheBodyHasACardField_FailsAsLocked(string body)
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Update_WhenTheBodyHasACardField_FailsAsLocked) + body.Length);
        UpdateVehicleInput input = JsonSerializer.Deserialize<UpdateVehicleInput>(body, JsonSerializerOptions.Web)!;

        Result<VehicleDetailOutput> result = await scenario.Update(scenario.UserId, scenario.VehicleId, input);

        Assert.Equal("vehicle.card_field_locked", result.Error!.Code);
    }

    [Fact]
    public async Task Update_WhenTheAmountIsNegative_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Update_WhenTheAmountIsNegative_Fails));

        Result<VehicleDetailOutput> result = await scenario.Update(scenario.UserId, scenario.VehicleId, new UpdateVehicleInput(null, -1m, null));

        Assert.Equal("vehicle.invalid_amount", result.Error!.Code);
    }

    private sealed class Scenario
    {
        private readonly TestDbContext context;
        private readonly Guid municipalityId;

        private Scenario(TestDbContext context, Guid userId, Guid municipalityId, Guid vehicleId, Guid coverPhotoId)
        {
            this.context = context;
            this.municipalityId = municipalityId;
            UserId = userId;
            VehicleId = vehicleId;
            CoverPhotoId = coverPhotoId;
        }

        public Guid UserId { get; }

        public Guid VehicleId { get; }

        public Guid CoverPhotoId { get; }

        public static async Task<Scenario> CreateAsync(string name)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name };
            context.Add(municipality);
            context.Add(user);
            await context.SaveChangesAsync();

            Scenario scenario = new(context, user.Id, municipality.Id, Guid.Empty, Guid.Empty);
            Vehicle vehicle = await scenario.AddVehicleAsync("ABC123", VehicleType.Car);

            VehiclePhoto cover = new()
            {
                VehicleId = vehicle.Id,
                FileKey = "photos/cover",
                ContentType = "image/jpeg",
                IsCover = true
            };
            context.Add(cover);
            await context.SaveChangesAsync();

            return new Scenario(context, user.Id, municipality.Id, vehicle.Id, cover.Id);
        }

        public async Task<Vehicle> AddVehicleAsync(string plate, VehicleType type)
        {
            Vehicle vehicle = new()
            {
                UserId = UserId,
                Plate = plate,
                Type = type,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark GT",
                Year = 2019,
                RegistrationMunicipalityId = municipalityId
            };
            context.Add(vehicle);
            context.Add(new OdometerReading { VehicleId = vehicle.Id, Km = 45000, ReadingDate = new DateOnly(2026, 1, 1), Source = OdometerSource.Initial });
            context.Add(new OdometerReading { VehicleId = vehicle.Id, Km = 52000, ReadingDate = new DateOnly(2026, 6, 1), Source = OdometerSource.Manual });
            await context.SaveChangesAsync();

            return vehicle;
        }

        public async Task<PagedOutput<VehicleListItemOutput>> List(Guid actorId, ListVehiclesInput input)
        {
            ListVehiclesUseCase useCase = new(
                new Repository<Vehicle>(context),
                new Repository<OdometerReading>(context),
                new Repository<DriverAssignment>(context),
                TestReaders.CreateFiguresReader(context));

            Result<PagedOutput<VehicleListItemOutput>> result = await useCase.ExecuteAsync(actorId, input, CancellationToken.None);

            return result.Value!;
        }

        public Task<Result<VehicleDetailOutput>> Get(Guid actorId, Guid vehicleId)
        {
            GetVehicleUseCase useCase = new(new Repository<Vehicle>(context), new Repository<VehicleModality>(context), new Repository<OdometerReading>(context), new DepreciationRules(),
                TestRules.CreateObligationsReader(context),
                new Repository<DriverAssignment>(context));

            return useCase.ExecuteAsync(actorId, vehicleId, CancellationToken.None);
        }

        public Task<Result<VehicleDetailOutput>> Update(Guid actorId, Guid vehicleId, UpdateVehicleInput input)
        {
            GetVehicleUseCase getVehicle = new(new Repository<Vehicle>(context), new Repository<VehicleModality>(context), new Repository<OdometerReading>(context), new DepreciationRules(),
                TestRules.CreateObligationsReader(context),
                new Repository<DriverAssignment>(context));
            UpdateVehicleUseCase useCase = new(new Repository<Vehicle>(context), new UnitOfWork(context), getVehicle);

            return useCase.ExecuteAsync(actorId, vehicleId, input, CancellationToken.None);
        }
    }
}
