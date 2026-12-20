using CarLedger.Database.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CarLedger.Database.Shared;

/// <summary>
/// Used only by <c>dotnet ef</c>: builds the context on Neon's direct endpoint
/// (<c>ConnectionStrings__DatabaseMigrations</c>), which the pooled one cannot replace for migrations.
/// The encryption key is not needed to build the model, so a throw-away one is used.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        string? connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DatabaseMigrations");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set ConnectionStrings__DatabaseMigrations (the direct Neon endpoint, see .env.example) before running dotnet ef.");
        }

        DbContextOptionsBuilder<AppDbContext> options = new();
        options.UseNpgsql(connectionString);
        options.UseSnakeCaseNamingConvention();

        string throwAwayKey = Convert.ToBase64String(new byte[32]);
        DataProtector protector = new(throwAwayKey);

        AppDbContext context = new(options.Options, protector);

        return context;
    }
}
