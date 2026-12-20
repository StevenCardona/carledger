using CarLedger.Database;
using CarLedger.Database.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Tests.Shared;

/// <summary>
/// <see cref="AppDbContext"/> plus the test-only entities, on an in-memory database.
/// </summary>
public class TestDbContext(DbContextOptions<AppDbContext> options, DataProtector protector) : AppDbContext(options, protector)
{
    public DbSet<TestEntity> TestEntities { get; set; } = null!;

    public DbSet<TestPlainEntity> TestPlainEntities { get; set; } = null!;

    public static TestDbContext CreateInMemory(string databaseName)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        DataProtector protector = TestKeys.CreateProtector();

        return new TestDbContext(options, protector);
    }
}
