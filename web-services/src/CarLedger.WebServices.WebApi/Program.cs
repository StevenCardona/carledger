// CarLedger Web API host: composes Application, Persistence, and Infrastructure;
// validates Clerk JWTs; migrates and optionally seeds demo data in Development.
using System.Text.Json;
using System.Threading.RateLimiting;
using CarLedger.WebServices.Application;
using CarLedger.WebServices.Infrastructure;
using CarLedger.WebServices.Infrastructure.Authentication;
using CarLedger.WebServices.Infrastructure.Storage;
using CarLedger.WebServices.Persistence;
using CarLedger.WebServices.Persistence.Seed;
using CarLedger.WebServices.WebApi;
using CarLedger.WebServices.WebApi.Middleware;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    "appsettings.Development.local.json",
    optional: true,
    reloadOnChange: true);

const long attachmentMultipartLimitBytes = (5L * 1024L * 1024L) + (100L * 1024L);
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = attachmentMultipartLimitBytes;
});

builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = attachmentMultipartLimitBytes;
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CarLedger Web Services",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Clerk session JWT. Example: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddApplication();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWebApi();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter(
        "attachment-content",
        limiter =>
        {
            limiter.PermitLimit = 60;
            limiter.Window = TimeSpan.FromMinutes(1);
            limiter.QueueLimit = 0;
        });
});

var corsOrigins = builder.Configuration.GetSection("Jwt:AuthorizedParties").Get<string[]>()
    ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (corsOrigins.Length > 0)
        {
            policy.WithOrigins(corsOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

JwtStartupGuard.EnsureValid(
    app.Services.GetRequiredService<IOptions<JwtOptions>>().Value,
    app.Environment);
StorageStartupGuard.EnsureValid(
    app.Services.GetRequiredService<IOptions<StorageOptions>>(),
    app.Environment);

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "CarLedger Web Services v1");
    });

    var seedDemo = app.Configuration.GetValue("Seed:DemoData", true);
    if (seedDemo)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("CarLedger.Seed");
        var db = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
        // Fail fast: a schema lag (e.g. missing consent_* columns) must not boot a broken API.
        await db.Database.MigrateAsync();
        try
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
            await seeder.SeedAsync();
            var catalogReferenceSeeder = scope.ServiceProvider.GetRequiredService<CatalogReferenceSeeder>();
            await catalogReferenceSeeder.SeedAsync();
            var colombiaCatalogSeeder =
                scope.ServiceProvider.GetRequiredService<ColombiaVehicleCatalogSeeder>();
            await colombiaCatalogSeeder.SeedAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(
                ex,
                "Development seed failed after migrate. Fix the error and restart; API will not start.");
            throw;
        }
    }
}

app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
