using System.Security.Claims;
using System.Text.Json;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Infrastructure.Authentication;
using CarLedger.WebServices.Infrastructure.Caching;
using CarLedger.WebServices.Infrastructure.Reference;
using CarLedger.WebServices.Infrastructure.Storage;
using CarLedger.WebServices.Infrastructure.Webhooks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace CarLedger.WebServices.Infrastructure;

public static class DependencyInjection
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        services.Configure<JwtOptions>(jwtSection);

        var jwtOptions = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
        if (string.IsNullOrWhiteSpace(jwtOptions.Authority))
        {
            throw new InvalidOperationException(
                "JWT Authority is required. Set Jwt__Authority to the Clerk issuer URL.");
        }

        var authorizedParties = jwtOptions.AuthorizedParties
            .Where(party => !string.IsNullOrWhiteSpace(party))
            .ToHashSet(StringComparer.Ordinal);

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = jwtOptions.Authority.TrimEnd('/');
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Authority.TrimEnd('/'),
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    NameClaimType = ClaimTypes.NameIdentifier
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (authorizedParties.Count == 0)
                        {
                            return Task.CompletedTask;
                        }

                        var authorizedParty = context.Principal?.FindFirst("azp")?.Value;
                        if (authorizedParty is null || !authorizedParties.Contains(authorizedParty))
                        {
                            context.Fail("Token authorized party is not allowed.");
                        }

                        return Task.CompletedTask;
                    },
                    OnAuthenticationFailed = context =>
                    {
                        LogJwtFailure(context.HttpContext, context.Exception?.Message);
                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        var reason = context.AuthenticateFailure?.Message
                            ?? context.ErrorDescription
                            ?? context.Error
                            ?? "Authentication is required.";
                        LogJwtFailure(context.HttpContext, reason);

                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        var payload = new
                        {
                            data = (object?)null,
                            messages = new[]
                            {
                                new { code = "UNAUTHORIZED", text = "Authentication is required." }
                            },
                            statusCode = StatusCodes.Status401Unauthorized
                        };

                        await context.Response.WriteAsync(
                            JsonSerializer.Serialize(payload, SerializerOptions));
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        var redisConnection = configuration["Redis:Connection"];
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(redisConnection));
            services.AddSingleton<ICachePort, RedisCachePort>();
            services.AddSingleton<IVehicleSummaryCache, RedisVehicleSummaryCache>();
        }
        else
        {
            services.AddSingleton<ICachePort, NoOpCachePort>();
            services.AddSingleton<IVehicleSummaryCache, NoOpVehicleSummaryCache>();
        }

        services.Configure<ReferenceApiKeyOptions>(
            configuration.GetSection(ReferenceApiKeyOptions.SectionName));
        services.Configure<ClerkWebhookOptions>(
            configuration.GetSection(ClerkWebhookOptions.SectionName));
        var clerkWebhookSecret = configuration["CLERK_WEBHOOK_SECRET"];
        if (!string.IsNullOrWhiteSpace(clerkWebhookSecret))
        {
            services.PostConfigure<ClerkWebhookOptions>(options =>
            {
                if (string.IsNullOrWhiteSpace(options.WebhookSecret))
                {
                    options.WebhookSecret = clerkWebhookSecret;
                }
            });
        }

        services.AddSingleton<IClerkWebhookSignatureVerifier, ClerkWebhookSignatureVerifier>();

        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.AddSingleton<IAttachmentContentTokenService, AttachmentContentTokenService>();
        services.AddSingleton<IObjectStorage>(ObjectStorageFactory.Create);

        return services;
    }

    /// <summary>
    /// Logs the JWT rejection reason in Development only. Never logs the token.
    /// </summary>
    private static void LogJwtFailure(HttpContext httpContext, string? reason)
    {
        var env = httpContext.RequestServices.GetService<IWebHostEnvironment>();
        if (env is null || !env.IsDevelopment())
        {
            return;
        }

        var logger = httpContext.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("CarLedger.JwtBearer");
        logger.LogWarning(
            "Clerk JWT rejected for {Method} {Path}: {Reason}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            reason ?? "unknown");
    }
}
