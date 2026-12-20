using CarLedger.Database.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Shared;

public class RepositoryTests
{
    [Fact]
    public async Task Add_DoesNotWriteUntilSaveChanges()
    {
        string databaseName = Guid.NewGuid().ToString();
        await using TestDbContext writeContext = TestDbContext.CreateInMemory(databaseName);
        await using TestDbContext readContext = TestDbContext.CreateInMemory(databaseName);
        Repository<TestEntity> repository = new(writeContext);
        UnitOfWork unitOfWork = new(writeContext);

        repository.Add(new TestEntity { Name = "Primera" });
        int rowsBeforeSave = readContext.TestEntities.Count();
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
        int rowsAfterSave = readContext.TestEntities.Count();

        Assert.Equal(0, rowsBeforeSave);
        Assert.Equal(1, rowsAfterSave);
    }

    [Fact]
    public async Task SaveChanges_SetsCreatedAtAndUpdatedAt_OnAdd()
    {
        await using TestDbContext dbContext = TestDbContext.CreateInMemory(Guid.NewGuid().ToString());
        Repository<TestEntity> repository = new(dbContext);
        UnitOfWork unitOfWork = new(dbContext);
        TestEntity entity = new() { Name = "Primera" };

        repository.Add(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        Assert.NotEqual(default, entity.CreatedAt);
        Assert.Equal(entity.CreatedAt, entity.UpdatedAt);
    }

    [Fact]
    public async Task Remove_OnAuditableEntity_SetsDeletedAtAndHidesTheRow()
    {
        await using TestDbContext dbContext = TestDbContext.CreateInMemory(Guid.NewGuid().ToString());
        Repository<TestEntity> repository = new(dbContext);
        UnitOfWork unitOfWork = new(dbContext);
        TestEntity entity = new() { Name = "Primera" };
        repository.Add(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        TestEntity? foundById = await repository.GetByIdAsync(entity.Id, CancellationToken.None);
        bool existsByName = await repository.AnyAsync(
            existingEntity => existingEntity.Name == "Primera",
            CancellationToken.None);
        int visibleRows = repository.Query().Count();
        int storedRows = dbContext.TestEntities.IgnoreQueryFilters().Count();

        Assert.NotNull(entity.DeletedAt);
        Assert.Null(foundById);
        Assert.False(existsByName);
        Assert.Equal(0, visibleRows);
        Assert.Equal(1, storedRows);
    }

    [Fact]
    public async Task Remove_OnPlainEntity_DeletesTheRow()
    {
        await using TestDbContext dbContext = TestDbContext.CreateInMemory(Guid.NewGuid().ToString());
        Repository<TestPlainEntity> repository = new(dbContext);
        UnitOfWork unitOfWork = new(dbContext);
        TestPlainEntity entity = new() { Name = "Primera" };
        repository.Add(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        int storedRows = dbContext.TestPlainEntities.Count();
        Assert.Equal(0, storedRows);
    }

    [Fact]
    public async Task Update_ChangesTheRowAndRefreshesUpdatedAt()
    {
        await using TestDbContext dbContext = TestDbContext.CreateInMemory(Guid.NewGuid().ToString());
        Repository<TestEntity> repository = new(dbContext);
        UnitOfWork unitOfWork = new(dbContext);
        TestEntity entity = new() { Name = "Primera" };
        repository.Add(entity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
        DateTimeOffset createdAt = entity.CreatedAt;

        TestEntity? loadedEntity = await repository.GetByIdAsync(entity.Id, CancellationToken.None);
        loadedEntity!.Name = "Cambiada";
        repository.Update(loadedEntity);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        Assert.Equal("Cambiada", loadedEntity.Name);
        Assert.Equal(createdAt, loadedEntity.CreatedAt);
        Assert.True(loadedEntity.UpdatedAt >= createdAt);
    }

    [Fact]
    public async Task Query_ComposesFilterOrderAndPaging()
    {
        await using TestDbContext dbContext = TestDbContext.CreateInMemory(Guid.NewGuid().ToString());
        Repository<TestEntity> repository = new(dbContext);
        UnitOfWork unitOfWork = new(dbContext);
        foreach (string name in new[] { "C", "A", "B", "D" })
        {
            repository.Add(new TestEntity { Name = name });
        }

        await unitOfWork.SaveChangesAsync(CancellationToken.None);

        List<string> secondPageNames = repository.Query()
            .OrderBy(entity => entity.Name)
            .Skip(1)
            .Take(2)
            .Select(entity => entity.Name)
            .ToList();

        Assert.Equal(new[] { "B", "C" }, secondPageNames);
    }
}
