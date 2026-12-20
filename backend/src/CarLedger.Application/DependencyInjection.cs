using CarLedger.Application.Profile.UseCases.AcceptConsent;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Application.Profile.UseCases.UpdateProfile;
using Microsoft.Extensions.DependencyInjection;

namespace CarLedger.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases. Each one is a concrete class injected straight into its controller.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetOrCreateCurrentUserUseCase>();
        services.AddScoped<GetProfileUseCase>();
        services.AddScoped<UpdateProfileUseCase>();
        services.AddScoped<AcceptConsentUseCase>();

        return services;
    }
}
