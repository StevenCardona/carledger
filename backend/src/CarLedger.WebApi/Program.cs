using CarLedger.Application;
using CarLedger.Application.Dashboard;
using CarLedger.Application.Legal.Rules;
using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Movements.Rules;
using CarLedger.Application.Profile;
using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Vehicles.Rules;
using CarLedger.Database;
using CarLedger.Database.Seeding;
using CarLedger.Infrastructure;
using CarLedger.Infrastructure.Ai;
using CarLedger.Infrastructure.Files;
using CarLedger.WebApi.Profile;
using CarLedger.WebApi.Shared.Auth;
using CarLedger.WebApi.Shared.Security;
using DotNetEnv;
using Serilog;
using System.Text.Json.Serialization;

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
builder.Configuration.AddJsonFile("prompts.json", optional: false, reloadOnChange: false);
PromptSettings promptSettings = builder.Configuration.GetSection("Prompts").Get<PromptSettings>()!;
AiSettings aiSettings = builder.Configuration.GetSection("Ai").Get<AiSettings>()!;

string vehicleRulesPath = Path.Combine(builder.Environment.ContentRootPath, "rules", "vehicle-types.json");
VehicleRules vehicleRules = VehicleRulesLoader.Load(vehicleRulesPath);

string depreciationRulesPath = Path.Combine(builder.Environment.ContentRootPath, "rules", "depreciation.json");
DepreciationRules depreciationRules = DepreciationRulesLoader.Load(depreciationRulesPath);

string legalRulesFolder = Path.Combine(builder.Environment.ContentRootPath, "rules");
LegalRules legalRules = LegalRulesLoader.Load(legalRulesFolder);

string movementWarningRulesPath = Path.Combine(builder.Environment.ContentRootPath, "rules", "movement-warnings.json");
MovementWarningRules movementWarningRules = MovementWarningRulesLoader.Load(movementWarningRulesPath);

string maintenanceRulesPath = Path.Combine(builder.Environment.ContentRootPath, "rules", "maintenance.json");
MaintenanceRules maintenanceRules = MaintenanceRulesLoader.Load(maintenanceRulesPath);

builder.Services.AddApplication(promptSettings, vehicleRules, depreciationRules, legalRules, movementWarningRules, maintenanceRules);
builder.Services.AddInfrastructure(aiSettings, builder.Environment.ContentRootPath);
builder.Services.Configure<FileStorageSettings>(builder.Configuration.GetSection(FileStorageSettings.SectionName));
builder.Services.Configure<ProfileSettings>(builder.Configuration.GetSection(ProfileSettings.SectionName));
builder.Services.Configure<AccountDeletionSettings>(builder.Configuration.GetSection(AccountDeletionSettings.SectionName));
builder.Services.AddHostedService<AccountAnonymizerJob>();
builder.Services.Configure<UpcomingSettings>(builder.Configuration.GetSection(UpcomingSettings.SectionName));
builder.Services.Configure<DashboardSettings>(builder.Configuration.GetSection(DashboardSettings.SectionName));
builder.AddApiSecurity();
builder.Services.AddClerkAuth(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connectionString = builder.Configuration.GetConnectionString("Database")!;
builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString);

WebApplication app = builder.Build();

app.UseApiSecurityBeforeAuth();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseApiSecurityAfterAuth();
app.UseMiddleware<CurrentUserMiddleware>();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

await using (AsyncServiceScope seedScope = app.Services.CreateAsyncScope())
{
    DatabaseSeeder seeder = seedScope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync(CancellationToken.None);
}

app.Run();
