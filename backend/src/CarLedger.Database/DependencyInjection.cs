using CarLedger.Database.Shared.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.Database;

public static class DependencyInjection
{
    /// <summary>
    /// Registers <see cref="AppDbContext"/> on Neon (pooled connection) with retry for cold starts,
    /// plus the repositories and the unit of work.
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("ConnectionStrings:Database is missing. Set it in .env.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure();
            });
            options.UseSnakeCaseNamingConvention();
        });

        services.AddScoped(typeof(IReadOnlyRepository<>), typeof(Repository<>));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
