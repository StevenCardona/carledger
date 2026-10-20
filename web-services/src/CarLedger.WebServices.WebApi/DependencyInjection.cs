using CarLedger.WebServices.WebApi.Identity;

namespace CarLedger.WebServices.WebApi;

/// <summary>Registers Web API–layer services (identity helpers, etc.).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddWebApi(this IServiceCollection services)
    {
        services.AddScoped<IClerkIdentityResolver, ClerkIdentityResolver>();
        return services;
    }
}
