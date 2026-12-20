using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.ConfirmIdCard;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Application.Profile.UseCases.UpdateProfile;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using CarLedger.Tests.Shared;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Profile;

public class ProfileUseCaseTests
{
    [Fact]
    public async Task GetOrCreateCurrentUser_CreatesTheUserAndOneGenericClient_OnlyOnce()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(GetOrCreateCurrentUser_CreatesTheUserAndOneGenericClient_OnlyOnce));
        GetOrCreateCurrentUserUseCase useCase = CreateGetOrCreate(context);

        Result<Guid> first = await useCase.ExecuteAsync("user_clerk_1", CancellationToken.None);
        Result<Guid> second = await useCase.ExecuteAsync("user_clerk_1", CancellationToken.None);

        Assert.Equal(first.Value, second.Value);
        Assert.Equal(1, await context.Set<User>().CountAsync());
        Person genericClient = await context.Set<Person>().SingleAsync();
        Assert.True(genericClient.IsGenericClient);
        Assert.Equal("Cliente ocasional", genericClient.FullName);
        Assert.Equal(first.Value, genericClient.UserId);
    }

    [Fact]
    public async Task GetOrCreateCurrentUser_NewUserGets15AlertLeadDays()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(GetOrCreateCurrentUser_NewUserGets15AlertLeadDays));
        Result<Guid> created = await CreateGetOrCreate(context).ExecuteAsync("user_clerk_2", CancellationToken.None);

        User user = await context.Set<User>().SingleAsync(candidate => candidate.Id == created.Value);

        Assert.Equal(15, user.AlertLeadDays);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(0)]
    [InlineData(30)]
    public async Task UpdateProfile_RejectsAlertLeadDaysThatAreNotOffered(int alertLeadDays)
    {
        using TestDbContext context = TestDbContext.CreateInMemory("UpdateProfile_Rejects_" + alertLeadDays);
        Guid userId = (await CreateGetOrCreate(context).ExecuteAsync("user_clerk_3", CancellationToken.None)).Value;

        Result<ProfileOutput> result = await CreateUpdate(context).ExecuteAsync(userId, new UpdateProfileInput("Ana Pérez", alertLeadDays), CancellationToken.None);

        Assert.Equal("profile.invalid_alert_lead_days", result.Error!.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(20)]
    public async Task UpdateProfile_SavesTheOfferedAlertLeadDays(int alertLeadDays)
    {
        using TestDbContext context = TestDbContext.CreateInMemory("UpdateProfile_Saves_" + alertLeadDays);
        Guid userId = (await CreateGetOrCreate(context).ExecuteAsync("user_clerk_4", CancellationToken.None)).Value;

        Result<ProfileOutput> result = await CreateUpdate(context).ExecuteAsync(userId, new UpdateProfileInput("  Ana Pérez ", alertLeadDays), CancellationToken.None);

        Assert.Null(result.Error);
        Assert.Equal(alertLeadDays, result.Value!.AlertLeadDays);
        Assert.Equal("Ana Pérez", result.Value.FullName);
    }

    [Fact]
    public async Task UpdateProfile_RequiresAName()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(UpdateProfile_RequiresAName));
        Guid userId = (await CreateGetOrCreate(context).ExecuteAsync("user_clerk_5", CancellationToken.None)).Value;

        Result<ProfileOutput> result = await CreateUpdate(context).ExecuteAsync(userId, new UpdateProfileInput("   ", 15), CancellationToken.None);

        Assert.Equal("profile.name_required", result.Error!.Code);
    }

    [Fact]
    public async Task ConfirmIdCard_OfAnotherUsersDocument_IsNotFound()
    {
        using TestDbContext context = TestDbContext.CreateInMemory(nameof(ConfirmIdCard_OfAnotherUsersDocument_IsNotFound));
        Guid owner = (await CreateGetOrCreate(context).ExecuteAsync("user_owner", CancellationToken.None)).Value;
        Guid stranger = (await CreateGetOrCreate(context).ExecuteAsync("user_stranger", CancellationToken.None)).Value;
        Document document = new()
        {
            UserId = owner,
            OwnerType = DocumentOwnerType.User,
            OwnerId = owner,
            Type = DocumentType.IdentityCard,
            FrontFileKey = new string('a', 32),
            ReadFieldsJson = "{}"
        };
        context.Add(document);
        await context.SaveChangesAsync();

        Repository<Document> documents = new(context);
        Repository<User> users = new(context);
        ConfirmIdCardUseCase useCase = new(documents, users, documents, users, new UnitOfWork(context));

        Result<IdCardOutput> result = await useCase.ExecuteAsync(stranger, document.Id, new ConfirmIdCardInput("123", null, null, null), CancellationToken.None);

        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        Assert.Null((await context.Set<Document>().SingleAsync()).ConfirmedAt);
    }

    private static GetOrCreateCurrentUserUseCase CreateGetOrCreate(TestDbContext context)
    {
        Repository<User> users = new(context);
        Repository<Person> people = new(context);

        return new GetOrCreateCurrentUserUseCase(users, users, people, new UnitOfWork(context));
    }

    private static UpdateProfileUseCase CreateUpdate(TestDbContext context)
    {
        Repository<User> users = new(context);
        Repository<Document> documents = new(context);
        GetProfileUseCase getProfile = new(users, documents);

        return new UpdateProfileUseCase(users, users, new UnitOfWork(context), getProfile);
    }
}
