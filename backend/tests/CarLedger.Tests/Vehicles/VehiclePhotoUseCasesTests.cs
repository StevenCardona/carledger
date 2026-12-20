using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Application.Vehicles.UseCases.AddVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.DeleteVehiclePhoto;
using CarLedger.Application.Vehicles.UseCases.GetVehiclePhotoFile;
using CarLedger.Application.Vehicles.UseCases.SetCoverPhoto;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Catalog;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarLedger.Tests.Vehicles;

public class VehiclePhotoUseCasesTests : IDisposable
{
    private static readonly byte[] Picture = [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4, 5, 6, 7, 8];

    private readonly string folder = Path.Combine(Path.GetTempPath(), "carledger-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, true);
        }
    }

    [Fact]
    public async Task Add_TheFirstPhotoIsTheCoverAndTheNextOnesAreNot()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Add_TheFirstPhotoIsTheCoverAndTheNextOnesAreNot));

        VehiclePhotoOutput first = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;
        VehiclePhotoOutput second = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;

        Assert.True(first.IsCover);
        Assert.False(second.IsCover);
    }

    [Fact]
    public async Task Add_ASixthPhoto_FailsWithThePhotoLimit()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Add_ASixthPhoto_FailsWithThePhotoLimit));
        for (int count = 0; count < 5; count++)
        {
            await scenario.AddAsync(scenario.UserId, Picture);
        }

        Result<VehiclePhotoOutput> result = await scenario.AddAsync(scenario.UserId, Picture);

        Assert.Equal("vehicle.photo_limit", result.Error!.Code);
        Assert.Equal(5, await scenario.Context.Set<VehiclePhoto>().CountAsync());
    }

    [Theory]
    [InlineData(new byte[] { })]
    [InlineData(new byte[] { 1, 2, 3, 4 })]
    public async Task Add_WhenTheFileIsNotAPicture_Fails(byte[] content)
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Add_WhenTheFileIsNotAPicture_Fails) + content.Length);

        Result<VehiclePhotoOutput> result = await scenario.AddAsync(scenario.UserId, content);

        Assert.Equal("vehicle.invalid_photo", result.Error!.Code);
    }

    [Fact]
    public async Task Delete_TheCover_MakesTheNextPhotoTheCover()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Delete_TheCover_MakesTheNextPhotoTheCover));
        VehiclePhotoOutput first = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;
        VehiclePhotoOutput second = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;

        Result result = await scenario.DeleteAsync(scenario.UserId, first.PhotoId);

        Assert.Null(result.Error);
        VehiclePhoto remaining = await scenario.Context.Set<VehiclePhoto>().SingleAsync(photo => photo.DeletedAt == null);
        Assert.Equal(second.PhotoId, remaining.Id);
        Assert.True(remaining.IsCover);
    }

    [Fact]
    public async Task SetCover_ChangesTheCover()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(SetCover_ChangesTheCover));
        await scenario.AddAsync(scenario.UserId, Picture);
        VehiclePhotoOutput second = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;

        Result result = await scenario.SetCoverAsync(scenario.UserId, second.PhotoId);

        Assert.Null(result.Error);
        List<VehiclePhoto> covers = await scenario.Context.Set<VehiclePhoto>().Where(photo => photo.IsCover).ToListAsync();
        Assert.Equal(second.PhotoId, Assert.Single(covers).Id);
    }

    [Fact]
    public async Task Get_ReturnsTheDecryptedPicture()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Get_ReturnsTheDecryptedPicture));
        VehiclePhotoOutput photo = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;

        Result<DocumentFileOutput> result = await scenario.GetAsync(scenario.UserId, photo.PhotoId);

        Assert.Equal(Picture, result.Value!.Content);
        Assert.Equal("image/jpeg", result.Value.ContentType);
    }

    [Fact]
    public async Task EveryOperation_WhenTheVehicleIsAnotherUsers_IsNotFound()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(EveryOperation_WhenTheVehicleIsAnotherUsers_IsNotFound));
        VehiclePhotoOutput photo = (await scenario.AddAsync(scenario.UserId, Picture)).Value!;
        Guid stranger = Guid.CreateVersion7();

        Result<VehiclePhotoOutput> add = await scenario.AddAsync(stranger, Picture);
        Result<DocumentFileOutput> get = await scenario.GetAsync(stranger, photo.PhotoId);
        Result cover = await scenario.SetCoverAsync(stranger, photo.PhotoId);
        Result delete = await scenario.DeleteAsync(stranger, photo.PhotoId);

        Assert.Equal("vehicle.not_found", add.Error!.Code);
        Assert.Equal("vehicle.not_found", get.Error!.Code);
        Assert.Equal("vehicle.not_found", cover.Error!.Code);
        Assert.Equal("vehicle.not_found", delete.Error!.Code);
    }

    [Fact]
    public async Task Get_WhenThePhotoDoesNotExist_IsNotFound()
    {
        Scenario scenario = await CreateScenarioAsync(nameof(Get_WhenThePhotoDoesNotExist_IsNotFound));

        Result<DocumentFileOutput> result = await scenario.GetAsync(scenario.UserId, Guid.CreateVersion7());

        Assert.Equal("vehicle.photo_not_found", result.Error!.Code);
    }

    private async Task<Scenario> CreateScenarioAsync(string name)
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
            RuntClass = "AUTOMOVIL",
            MakeName = "Chevrolet",
            LineName = "Spark GT",
            Year = 2019,
            RegistrationMunicipalityId = municipality.Id
        };
        context.Add(vehicle);
        await context.SaveChangesAsync();

        FileStorageSettings settings = new() { RootPath = folder };
        FileStorage storage = new(TestKeys.CreateProtector(), Options.Create(settings), Path.GetTempPath());

        Scenario scenario = new(name, context, storage, settings, user.Id, vehicle.Id);

        return scenario;
    }

    private sealed class Scenario(string name, TestDbContext context, FileStorage storage, FileStorageSettings settings, Guid userId, Guid vehicleId)
    {
        public TestDbContext Context { get; } = context;

        public Guid UserId { get; } = userId;

        public Task<Result<VehiclePhotoOutput>> AddAsync(Guid actorId, byte[] content)
        {
            TestDbContext operationContext = TestDbContext.CreateInMemory(name);
            AddVehiclePhotoUseCase useCase = new(
                new Repository<Vehicle>(operationContext),
                new Repository<VehiclePhoto>(operationContext),
                new UnitOfWork(operationContext),
                storage,
                Options.Create(settings));

            return useCase.ExecuteAsync(actorId, vehicleId, new AddVehiclePhotoInput(new UploadedFile(content)), CancellationToken.None);
        }

        public Task<Result> SetCoverAsync(Guid actorId, Guid photoId)
        {
            TestDbContext operationContext = TestDbContext.CreateInMemory(name);
            SetCoverPhotoUseCase useCase = new(new Repository<Vehicle>(operationContext), new Repository<VehiclePhoto>(operationContext), new UnitOfWork(operationContext));

            return useCase.ExecuteAsync(actorId, vehicleId, photoId, CancellationToken.None);
        }

        public Task<Result> DeleteAsync(Guid actorId, Guid photoId)
        {
            TestDbContext operationContext = TestDbContext.CreateInMemory(name);
            DeleteVehiclePhotoUseCase useCase = new(new Repository<Vehicle>(operationContext), new Repository<VehiclePhoto>(operationContext), new UnitOfWork(operationContext), storage);

            return useCase.ExecuteAsync(actorId, vehicleId, photoId, CancellationToken.None);
        }

        public Task<Result<DocumentFileOutput>> GetAsync(Guid actorId, Guid photoId)
        {
            TestDbContext operationContext = TestDbContext.CreateInMemory(name);
            GetVehiclePhotoFileUseCase useCase = new(new Repository<Vehicle>(operationContext), new Repository<VehiclePhoto>(operationContext), storage);

            return useCase.ExecuteAsync(actorId, vehicleId, photoId, CancellationToken.None);
        }
    }
}
