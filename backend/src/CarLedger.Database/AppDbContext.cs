using Microsoft.EntityFrameworkCore;

namespace CarLedger.Database;

/// <summary>
/// The single EF Core context. Domain entities are added from BC-03.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
