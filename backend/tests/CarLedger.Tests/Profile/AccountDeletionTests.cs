using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.AnonymizeDeletedAccounts;
using CarLedger.Application.Profile.UseCases.DeleteAccount;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Infrastructure.Files;
using CarLedger.Models.Catalog;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarLedger.Tests.Profile;

public class AccountDeletionTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "carledger-tests-" + Guid.NewGuid().ToString("N"));
    private readonly FileStorage fileStorage;

    public AccountDeletionTests()
    {
        FileStorageSettings settings = new() { RootPath = folder };
        fileStorage = new FileStorage(TestKeys.CreateProtector(), Options.Create(settings), Path.GetTempPath());
    }

    [Fact]
    public async Task Delete_HidesTheAccountAtOnce_AndSigningInAgainStartsAnEmptyAccount()
    {
        TestDbContext context = TestDbContext.CreateInMemory(nameof(Delete_HidesTheAccountAtOnce_AndSigningInAgainStartsAnEmptyAccount));
        Guid userId = await SeedAccountAsync(context, "user_delete", null);

        await new DeleteAccountUseCase(new Repository<User>(context), new UnitOfWork(context)).ExecuteAsync(userId, CancellationToken.None);
        Result<Guid> again = await CreateProvisioning(context).ExecuteAsync("user_delete", CancellationToken.None);

        Assert.False(await context.Set<User>().AnyAsync(user => user.Id == userId));
        Assert.NotEqual(userId, again.Value);
        Assert.False(await context.Set<Vehicle>().AnyAsync(vehicle => vehicle.UserId == again.Value));
    }

    [Fact]
    public async Task Anonymize_AfterTheRetentionPeriod_DeletesTheFilesAndClearsThePersonalColumns()
    {
        TestDbContext context = TestDbContext.CreateInMemory(nameof(Anonymize_AfterTheRetentionPeriod_DeletesTheFilesAndClearsThePersonalColumns));
        string fileKey = await fileStorage.SaveAsync([1, 2, 3], CancellationToken.None);
        Guid userId = await SeedAccountAsync(context, "user_anonymize", fileKey);
        await new DeleteAccountUseCase(new Repository<User>(context), new UnitOfWork(context)).ExecuteAsync(userId, CancellationToken.None);
        context.ChangeTracker.Clear();

        int notYet = await CreateAnonymizer(context, 30).ExecuteAsync(CancellationToken.None);
        int anonymized = await CreateAnonymizer(context, 0).ExecuteAsync(CancellationToken.None);
        context.ChangeTracker.Clear();

        Assert.Equal(0, notYet);
        Assert.Equal(1, anonymized);
        Assert.Null(await fileStorage.ReadAsync(fileKey, CancellationToken.None));
        User user = await context.Set<User>().IgnoreQueryFilters().SingleAsync(candidate => candidate.Id == userId);
        Assert.Null(user.FullName);
        Assert.Null(user.IdentityDocumentNumber);
        Assert.StartsWith(DeletedAccount.AnonymizedPrefix, user.ClerkUserId);
        Person driver = await context.Set<Person>().SingleAsync(person => person.UserId == userId && !person.IsGenericClient);
        Assert.Equal(DeletedAccount.AnonymizedPersonName, driver.FullName);
        Assert.Null(driver.DocumentNumber);
        Assert.Null(driver.Phone);
        Vehicle vehicle = await context.Set<Vehicle>().SingleAsync(candidate => candidate.UserId == userId);
        Assert.Null(vehicle.OwnerName);
        Assert.Null(vehicle.OwnerDocumentNumber);
        Assert.False(await context.Set<Document>().AnyAsync(document => document.UserId == userId));
        Assert.Equal(0, await CreateAnonymizer(context, 0).ExecuteAsync(CancellationToken.None));
    }

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    private static async Task<Guid> SeedAccountAsync(TestDbContext context, string clerkUserId, string? fileKey)
    {
        Department department = new() { DaneCode = "11", Name = "Bogotá" };
        Municipality municipality = new() { DaneCode = "11001", Name = "Bogotá", NormalizedName = "BOGOTA", Department = department };
        User user = new() { ClerkUserId = clerkUserId, FullName = "Ana Pérez", IdentityDocumentNumber = "1020304050" };
        Person driver = new() { User = user, FullName = "Carlos Ruiz", DocumentNumber = "79000000", Phone = "3001234567" };
        Vehicle vehicle = new()
        {
            User = user,
            Plate = "ABC123",
            Type = VehicleType.Car,
            RuntClass = "AUTOMOVIL",
            Service = ServiceType.Private,
            MakeName = "Marca",
            LineName = "Línea",
            Year = 2020,
            RegistrationMunicipality = municipality,
            OwnerName = "Ana Pérez",
            OwnerDocumentNumber = "1020304050"
        };
        context.AddRange(user, driver, vehicle);
        if (fileKey is not null)
        {
            context.Add(new Document
            {
                User = user,
                OwnerType = DocumentOwnerType.User,
                OwnerId = user.Id,
                Type = DocumentType.IdentityCard,
                FrontFileKey = fileKey,
                UploadedAt = DateTimeOffset.UtcNow,
                IsCurrent = true
            });
        }

        await context.SaveChangesAsync();

        return user.Id;
    }

    private static GetOrCreateCurrentUserUseCase CreateProvisioning(TestDbContext context)
    {
        Repository<User> users = new(context);

        return new GetOrCreateCurrentUserUseCase(users, users, new Repository<Person>(context), new UnitOfWork(context));
    }

    private AnonymizeDeletedAccountsUseCase CreateAnonymizer(TestDbContext context, int retentionDays)
    {
        AnonymizeDeletedAccountsUseCase useCase = new(
            new Repository<User>(context),
            new Repository<Person>(context),
            new Repository<Vehicle>(context),
            new Repository<Document>(context),
            new Repository<Attachment>(context),
            new Repository<VehiclePhoto>(context),
            new UnitOfWork(context),
            fileStorage,
            Options.Create(new AccountDeletionSettings { RetentionDays = retentionDays }));

        return useCase;
    }
}
