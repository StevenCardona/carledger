using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Application.Vehicles.UseCases.CreateVehicle;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Vehicles;

public class CreateVehicleUseCaseTests
{
    private static readonly VehicleRules Rules = LoadRules();

    [Fact]
    public async Task Create_WhenTheFormMatchesTheCard_CreatesTheVehicleItsFirstReadingAndItsModality()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WhenTheFormMatchesTheCard_CreatesTheVehicleItsFirstReadingAndItsModality));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput());

        Assert.Null(result.Error);
        Vehicle vehicle = await scenario.Context.Set<Vehicle>().SingleAsync();
        Assert.Equal("ABC123", vehicle.Plate);
        Assert.Equal(VehicleStatus.Active, vehicle.Status);
        Assert.Equal(VehicleType.Car, vehicle.Type);
        Assert.Equal(2019, vehicle.Year);
        Assert.False(vehicle.IsInUserName);
        OdometerReading reading = await scenario.Context.Set<OdometerReading>().SingleAsync();
        Assert.Equal(45000, reading.Km);
        Assert.Equal(OdometerSource.Initial, reading.Source);
        // The in-memory provider cannot read the JSON details, so only the modality column is read.
        Modality modality = await scenario.Context.Set<VehicleModality>().Select(vehicleModality => vehicleModality.Modality).SingleAsync();
        Assert.Equal(Modality.PersonalUse, modality);
        Document card = await scenario.Context.Set<Document>().SingleAsync();
        Assert.Equal(DocumentOwnerType.Vehicle, card.OwnerType);
        Assert.Equal(vehicle.Id, card.OwnerId);
        Assert.True(card.IsCurrent);
        Assert.NotNull(card.ConfirmedAt);
    }

    [Fact]
    public async Task Create_WhenTheYearIsChanged_FailsWithTheDifferenceAndCreatesNothing()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WhenTheYearIsChanged_FailsWithTheDifferenceAndCreatesNothing));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { Year = 2018 });

        Assert.Equal("vehicle.card_mismatch", result.Error!.Code);
        CardDifference difference = Assert.Single((IReadOnlyList<CardDifference>)result.Error.Fields!);
        Assert.Equal(new CardDifference("year", "2019", "2018"), difference);
        Assert.Equal(0, await scenario.Context.Set<Vehicle>().CountAsync());
        Assert.Null((await scenario.Context.Set<Document>().SingleAsync()).ConfirmedAt);
    }

    [Fact]
    public async Task Create_WhenAMustMatchFieldWasNotRead_AsksForAnotherPhoto()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WhenAMustMatchFieldWasNotRead_AsksForAnotherPhoto), card =>
        {
            card.Line = null;
        });

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput());

        Assert.Equal("vehicle.card_unreadable", result.Error!.Code);
        Assert.Equal(["line"], (IReadOnlyList<string>)result.Error.Fields!);
        Assert.Equal(0, await scenario.Context.Set<Vehicle>().CountAsync());
    }

    [Fact]
    public async Task Create_InMyName_WhenTheCardOwnerIsAnotherPerson_FailsWithOwnerMismatch()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_InMyName_WhenTheCardOwnerIsAnotherPerson_FailsWithOwnerMismatch), userDocument: "1234567890");

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { IsInMyName = true });

        Assert.Equal("vehicle.owner_mismatch", result.Error!.Code);
        Assert.Equal(0, await scenario.Context.Set<Vehicle>().CountAsync());
    }

    [Fact]
    public async Task Create_InMyName_WhenTheCardOwnerIsTheUser_CreatesItFlaggedAsInTheUsersName()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_InMyName_WhenTheCardOwnerIsTheUser_CreatesItFlaggedAsInTheUsersName), userDocument: "9.876.543.210");

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { IsInMyName = true });

        Assert.Null(result.Error);
        Assert.True(result.Value!.IsInUserName);
    }

    [Fact]
    public async Task Create_InMyName_WithoutAConfirmedIdCard_AsksForIt()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_InMyName_WithoutAConfirmedIdCard_AsksForIt));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { IsInMyName = true });

        Assert.Equal("vehicle.id_card_required", result.Error!.Code);
    }

    [Fact]
    public async Task Create_NotInMyName_WithAnotherOwnersCard_IsCreatedAndFlagged()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_NotInMyName_WithAnotherOwnersCard_IsCreatedAndFlagged), userDocument: "1234567890");

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { IsInMyName = false });

        Assert.Null(result.Error);
        Vehicle vehicle = await scenario.Context.Set<Vehicle>().SingleAsync();
        Assert.False(vehicle.IsInUserName);
    }

    [Fact]
    public async Task Create_WithATypeThatDoesNotMatchTheCardClass_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithATypeThatDoesNotMatchTheCardClass_Fails));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { Type = VehicleType.Motorcycle });

        Assert.Equal("vehicle.type_not_allowed", result.Error!.Code);
    }

    [Fact]
    public async Task Create_WithAModalityThatTheTypeDoesNotAllow_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithAModalityThatTheTypeDoesNotAllow_Fails));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { Modality = Modality.SpecialSchool });

        Assert.Equal("vehicle.modality_not_allowed", result.Error!.Code);
    }

    [Fact]
    public async Task Create_WhenThePlateIsAlreadyActiveInTheAccount_FailsWithAConflict()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WhenThePlateIsAlreadyActiveInTheAccount_FailsWithAConflict));
        await scenario.CreateAsync(scenario.ValidInput());
        Guid secondCard = await scenario.AddPendingCardAsync();

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { CardReadingId = secondCard });

        Assert.Equal("vehicle.plate_taken", result.Error!.Code);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(1, await scenario.Context.Set<Vehicle>().CountAsync());
    }

    [Fact]
    public async Task Create_WithTheCardOfAnotherUser_IsNotFound()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithTheCardOfAnotherUser_IsNotFound));

        Result<VehicleCreatedOutput> result = await scenario.CreateAs(Guid.NewGuid(), scenario.ValidInput());

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
    }

    [Fact]
    public async Task Create_WithoutAMunicipality_Fails()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_WithoutAMunicipality_Fails));

        Result<VehicleCreatedOutput> result = await scenario.CreateAsync(scenario.ValidInput() with { RegistrationMunicipalityId = null });

        Assert.Equal("vehicle.municipality_not_found", result.Error!.Code);
    }

    [Fact]
    public async Task Create_TheFieldsTheCardShows_AreTakenFromTheCardNotTheForm()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_TheFieldsTheCardShows_AreTakenFromTheCardNotTheForm));

        await scenario.CreateAsync(scenario.ValidInput() with { Color = "ROJO", Vin = "FORMVIN" });

        Vehicle vehicle = await scenario.Context.Set<Vehicle>().SingleAsync();
        Assert.Equal("BLANCO", vehicle.Color);
        Assert.Equal("9GAXX", vehicle.Vin);
    }

    [Fact]
    public async Task Create_TheFieldsTheCardDoesNotShow_AreTakenFromTheForm()
    {
        Scenario scenario = await Scenario.CreateAsync(nameof(Create_TheFieldsTheCardDoesNotShow_AreTakenFromTheForm), card =>
        {
            card.Color = null;
        });

        await scenario.CreateAsync(scenario.ValidInput() with { Color = "ROJO" });

        Vehicle vehicle = await scenario.Context.Set<Vehicle>().SingleAsync();
        Assert.Equal("ROJO", vehicle.Color);
    }

    private static VehicleRules LoadRules()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "rules", "vehicle-types.json");

        return VehicleRulesLoader.Load(path);
    }

    private sealed class Scenario
    {
        private readonly Guid userId;
        private readonly Guid municipalityId;
        private readonly CreateVehicleUseCase useCase;
        private readonly RegistrationCardReading card;

        private Scenario(TestDbContext context, Guid userId, Guid municipalityId, Guid cardId, RegistrationCardReading card)
        {
            Context = context;
            this.userId = userId;
            this.municipalityId = municipalityId;
            CardId = cardId;
            this.card = card;
            useCase = CreateUseCase(context);
        }

        public TestDbContext Context { get; }

        public Guid CardId { get; }

        public static async Task<Scenario> CreateAsync(string name, Action<RegistrationCardReading>? changeCard = null, string? userDocument = null)
        {
            TestDbContext context = TestDbContext.CreateInMemory(name);
            Department department = new() { DaneCode = "05", Name = "Antioquia" };
            Municipality municipality = new() { DaneCode = "05001", Name = "Medellín", NormalizedName = "MEDELLIN", Department = department };
            User user = new() { ClerkUserId = "user_" + name, IdentityDocumentNumber = userDocument };
            context.Add(municipality);
            context.Add(user);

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
                Color = "BLANCO",
                Vin = "9GAXX",
                OwnerName = "OTRA PERSONA",
                OwnerDocumentNumber = "9.876.543.210"
            };
            changeCard?.Invoke(card);

            Document document = NewCardDocument(user.Id, card);
            context.Add(document);
            await context.SaveChangesAsync();

            Scenario scenario = new(context, user.Id, municipality.Id, document.Id, card);

            return scenario;
        }

        public async Task<Guid> AddPendingCardAsync()
        {
            Document document = NewCardDocument(userId, card);
            Context.Add(document);
            await Context.SaveChangesAsync();

            return document.Id;
        }

        public CreateVehicleInput ValidInput()
        {
            CreateVehicleInput input = new(
                CardId, "ABC123", "AUTOMOVIL", ServiceType.Private, "Chevrolet", "Spark GT", 2019, 1197, FuelType.Gasoline,
                null, null, null, null, null, null, null, null, null, null, null,
                VehicleType.Car, null, null, municipalityId, 45000, false, null, null, null);

            return input;
        }

        public async Task<Result<VehicleCreatedOutput>> CreateAsync(CreateVehicleInput input)
        {
            Result<VehicleCreatedOutput> result = await useCase.ExecuteAsync(userId, input, CancellationToken.None);

            return result;
        }

        public async Task<Result<VehicleCreatedOutput>> CreateAs(Guid otherUserId, CreateVehicleInput input)
        {
            Result<VehicleCreatedOutput> result = await useCase.ExecuteAsync(otherUserId, input, CancellationToken.None);

            return result;
        }

        private static Document NewCardDocument(Guid ownerUserId, RegistrationCardReading reading)
        {
            Document document = new()
            {
                UserId = ownerUserId,
                OwnerType = DocumentOwnerType.User,
                OwnerId = ownerUserId,
                Type = DocumentType.RegistrationCard,
                FrontFileKey = new string('a', 32),
                ReadFieldsJson = JsonSerializer.Serialize(reading),
                UploadedAt = DateTimeOffset.UtcNow
            };

            return document;
        }

        private static CreateVehicleUseCase CreateUseCase(TestDbContext context)
        {
            Repository<Document> documents = new(context);
            Repository<User> users = new(context);
            Repository<Municipality> municipalities = new(context);
            Repository<Vehicle> vehicles = new(context);
            Repository<VehicleMake> makes = new(context);
            Repository<VehicleModel> models = new(context);
            Repository<OdometerReading> odometerReadings = new(context);
            Repository<VehicleModality> modalities = new(context);

            return new CreateVehicleUseCase(
                Rules, documents, users, municipalities, vehicles, new VehicleCatalogLookup(makes, models),
                documents, vehicles, odometerReadings, modalities, new UnitOfWork(context));
        }
    }
}
