using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace CarLedger.WebApi.Shared.Auth;

/// <summary>
/// Accepts only session tokens issued by this Clerk instance: signature (from its JWKS), issuer, lifetime and
/// <c>azp</c> are checked. Every route needs one unless it is marked <c>[AllowAnonymous]</c>.
/// </summary>
public static class ClerkAuth
{
    public static IServiceCollection AddClerkAuth(this IServiceCollection services, IConfiguration configuration)
    {
        ClerkSettings settings = configuration.GetSection(ClerkSettings.SectionName).Get<ClerkSettings>() ?? new ClerkSettings();
        settings.Validate();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = settings.Authority;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Authority,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(10)
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        string? authorizedParty = context.Principal?.FindFirstValue("azp");
                        bool hasParty = authorizedParty is not null;
                        bool isAllowed = !hasParty || settings.AuthorizedParties.Contains(authorizedParty!);
                        if (!isAllowed)
                        {
                            context.Fail("The token was issued for an origin that is not allowed.");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });

        return services;
    }
}
