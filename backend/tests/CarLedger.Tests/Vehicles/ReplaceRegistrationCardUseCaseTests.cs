using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.GetVehicle;
using CarLedger.Application.Vehicles.UseCases.ListVehicleDocuments;
using CarLedger.Application.Vehicles.UseCases.ReplaceRegistrationCard;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Vehicles;

/// <summary>
/// The in-memory database cannot read the modality JSON, so the success path of a new card (which ends in the vehicle
/// detail) is checked against the running API; here the refusals that happen before it are covered.
/// </summary>
public class ReplaceRegistrationCardUseCaseTests
{
    private static readonly VehicleRules Rules = VehicleRulesLoader.Load(Path.Combine(AppContext.BaseDirectory, "rules", "vehicle-types.json"));

    [Fact]
    public async Task Replace_WhenTheVehicleIsAnotherUsers_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WhenTheVehicleIsAnotherUsers_IsNotFound));

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(Guid.CreateVersion7(), scenario.MatchingInput());

        Assert.Equal("vehicle.not_found", result.Error!.Code);
    }

    [Fact]
    public async Task Replace_WhenTheReadingIsNotTheUsers_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WhenTheReadingIsNotTheUsers_IsNotFound));

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput() with { CardReadingId = Guid.CreateVersion7() });

        Assert.Equal("document.not_found", result.Error!.Code);
    }

    [Fact]
    public async Task Replace_WhenTheFormDiffersFromTheCard_FailsAndChangesNothing()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WhenTheFormDiffersFromTheCard_FailsAndChangesNothing));

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput() with { Year = 2018 });

        Assert.Equal("vehicle.card_mismatch", result.Error!.Code);
        Vehicle vehicle = await scenario.Context.Set<Vehicle>().SingleAsync(candidate => candidate.Id == scenario.VehicleId);
        Assert.Equal("OLD111", vehicle.Plate);
        Assert.Null((await scenario.Context.Set<Document>().SingleAsync()).ConfirmedAt);
    }

    [Fact]
    public async Task Replace_WhenTheNewPlateBelongsToAnotherActiveVehicle_FailsWithPlateTaken()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WhenTheNewPlateBelongsToAnotherActiveVehicle_FailsWithPlateTaken));
        await scenario.AddVehicleAsync("ABC123");

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput());

        Assert.Equal("vehicle.plate_taken", result.Error!.Code);
    }

    [Fact]
    public async Task Replace_WhenTheTypeDoesNotFitTheCard_FailsWithTypeNotAllowed()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WhenTheTypeDoesNotFitTheCard_FailsWithTypeNotAllowed), VehicleType.Motorcycle);

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput());

        Assert.Equal("vehicle.type_not_allowed", result.Error!.Code);
    }

    [Fact]
    public async Task Replace_InMyName_WhenTheCardOwnerIsAnotherPerson_FailsWithOwnerMismatch()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_InMyName_WhenTheCardOwnerIsAnotherPerson_FailsWithOwnerMismatch), userDocument: "1234567890");

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput() with { IsInMyName = true });

        Assert.Equal("vehicle.owner_mismatch", result.Error!.Code);
    }

    [Fact]
    public async Task Replace_WithoutSayingIfItIsInMyName_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Replace_WithoutSayingIfItIsInMyName_Fails));

        Result<VehicleDetailOutput> result = await scenario.ReplaceAsync(scenario.UserId, scenario.MatchingInput() with { IsInMyName = null });

        Assert.Equal("vehicle.in_my_name_required", result.Error!.Code);
    }

    [Fact]
    public async Task ListDocuments_ReturnsTheConfirmedCardsNewestFirst_AndIsNotFoundForAnotherUser()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(ListDocuments_ReturnsTheConfirmedCardsNewestFirst_AndIsNotFoundForAnotherUser));
        await scenario.AddConfirmedCardAsync(DateTimeOffset.UtcNow.AddDays(-30), false);
        await scenario.AddConfirmedCardAsync(DateTimeOffset.UtcNow, true);

        Result<IReadOnlyList<VehicleDocumentOutput>> own = await scenario.ListAsync(scenario.UserId);
        Result<IReadOnlyList<VehicleDocumentOutput>> stranger = await scenario.ListAsync(Guid.CreateVersion7());

        Assert.Equal([true, false], own.Value!.Select(card => card.IsCurrent).ToArray());
        Assert.Equal("vehicle.not_found", stranger.Error!.Code);
    }

    private sealed class Scenario
    {
        private readonly Guid municipalityId;
        private readonly Guid cardId;

        private Scenario(TestDbContext context, Guid userId, Guid municipalityId, Guid vehicleId, Guid cardId)
        {
            Context = context;
            UserId = userId;
            this.municipalityId = municipalityId;
            VehicleId = vehicleId;
            this.cardId = cardId;
        }

        public TestDbContext Context { get; }

        public Guid UserId { get; }

        public Guid VehicleId { get; }

        public static async Task<Scenario> CreateAsync(string name, VehicleType type = VehicleType.Car, string? userDocument = null)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name, IdentityDocumentNumber = userDocument };
            context.Add(municipality);
            context.Add(user);

            Vehicle vehicle = NewVehicle(user.Id, municipality.Id, "OLD111", type);
            context.Add(vehicle);

            RegistrationCardReading card = new()
            {
                Plate = "ABC 123",
                VehicleClass = "AUTOMÓVIL",
                ServiceType = "PARTICULAR",
                Brand = "CHEVROLET",
                Line = "SPARK GT",
                Model = "2019",
                DisplacementCc = "1197",
                Fuel = "GASOLINA",
                OwnerName = "OTRA PERSONA",
                OwnerDocumentNumber = "9.876.543.210"
            };
            Document document = new()
            {
                UserId = user.Id,
                OwnerType = DocumentOwnerType.User,
                OwnerId = user.Id,
                Type = DocumentType.RegistrationCard,
                FrontFileKey = new string('a', 32),
                ReadFieldsJson = JsonSerializer.Serialize(card),
                UploadedAt = DateTimeOffset.UtcNow
            };
            context.Add(document);
            await context.SaveChangesAsync();

            Scenario scenario = new(context, user.Id, municipality.Id, vehicle.Id, document.Id);

            return scenario;
        }

        public ReplaceRegistrationCardInput MatchingInput()
        {
            ReplaceRegistrationCardInput input = new(
                cardId, "ABC123", "AUTOMOVIL", ServiceType.Private, "Chevrolet", "Spark GT", 2019, 1197, FuelType.Gasoline,
                null, null, null, null, false);

            return input;
        }

        public async Task AddVehicleAsync(string plate)
        {
            Vehicle vehicle = NewVehicle(UserId, municipalityId, plate, VehicleType.Car);
            Context.Add(vehicle);
            await Context.SaveChangesAsync();
        }

        public async Task AddConfirmedCardAsync(DateTimeOffset confirmedAt, bool isCurrent)
        {
            Document document = new()
            {
                UserId = UserId,
                OwnerType = DocumentOwnerType.Vehicle,
                OwnerId = VehicleId,
                Type = DocumentType.RegistrationCard,
                FrontFileKey = new string('b', 32),
                UploadedAt = confirmedAt,
                ConfirmedAt = confirmedAt,
                IsCurrent = isCurrent
            };
            Context.Add(document);
            await Context.SaveChangesAsync();
        }

        public Task<Result<VehicleDetailOutput>> ReplaceAsync(Guid actorId, ReplaceRegistrationCardInput input)
        {
            return Replace(Context, actorId, input);
        }

        public Task<Result<IReadOnlyList<VehicleDocumentOutput>>> ListAsync(Guid actorId)
        {
            ListVehicleDocumentsUseCase useCase = new(new Repository<Vehicle>(Context), new Repository<Document>(Context));

            return useCase.ExecuteAsync(actorId, VehicleId, CancellationToken.None);
        }

        private Task<Result<VehicleDetailOutput>> Replace(TestDbContext context, Guid actorId, ReplaceRegistrationCardInput input)
        {
            GetVehicleUseCase getVehicle = new(
                new Repository<Vehicle>(context), new Repository<VehicleModality>(context), new Repository<OdometerReading>(context), new DepreciationRules(),
                TestRules.CreateObligationsReader(context),
                new Repository<DriverAssignment>(context));
            ReplaceRegistrationCardUseCase useCase = new(
                Rules,
                new VehicleCatalogLookup(new Repository<VehicleMake>(context), new Repository<VehicleModel>(context)),
                new Repository<User>(context),
                new Repository<Municipality>(context),
                new Repository<Vehicle>(context),
                new Repository<Document>(context),
                new Repository<VehicleModality>(context),
                new UnitOfWork(context),
                getVehicle);

            return useCase.ExecuteAsync(actorId, VehicleId, input, CancellationToken.None);
        }

        private static Vehicle NewVehicle(Guid userId, Guid municipalityId, string plate, VehicleType type)
        {
            Vehicle vehicle = new()
            {
                UserId = userId,
                Plate = plate,
                Type = type,
                RuntClass = "AUTOMOVIL",
                Service = ServiceType.Private,
                MakeName = "Chevrolet",
                LineName = "Spark GT",
                Year = 2019,
                RegistrationMunicipalityId = municipalityId
            };

            return vehicle;
        }
    }
}
