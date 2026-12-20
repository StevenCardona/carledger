using System.Text.Json.Serialization;
using CarLedger.Database;
using CarLedger.Database.Seeding;
using DotNetEnv;
using Serilog;

// The repo-root .env holds the local secrets; TraversePath finds it from backend/src/CarLedger.WebApi.
Env.TraversePath().Load();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddEnvironmentVariables();

string logFilePath = Path.Combine(builder.Environment.ContentRootPath, "..", "..", "..", "logs", "carledger-.log");

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console()
        .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day);
});

builder.Services.AddDatabase(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connectionString = builder.Configuration.GetConnectionString("Database")!;
builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString);

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapHealthChecks("/health");

await using (AsyncServiceScope seedScope = app.Services.CreateAsyncScope())
{
    DatabaseSeeder seeder = seedScope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync(CancellationToken.None);
}

app.Run();
