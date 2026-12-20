using CarLedger.Database;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Shared;

/// <summary>
/// <see cref="AppDbContext"/> plus the test-only entities, on an in-memory database.
/// </summary>
public class TestDbContext(DbContextOptions<AppDbContext> options) : AppDbContext(options)
{
    public DbSet<TestEntity> TestEntities { get; set; } = null!;

    public DbSet<TestPlainEntity> TestPlainEntities { get; set; } = null!;

    public static TestDbContext CreateInMemory(string databaseName)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        return new TestDbContext(options);
    }
}
