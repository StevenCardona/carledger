using Microsoft.Extensions.Hosting;

namespace CarLedger.WebServices.Infrastructure.Authentication;

/// <summary>Fails fast when JWT authorized parties are misconfigured outside Development.</summary>
public static class JwtStartupGuard
{
    public static void EnsureValid(JwtOptions options, IHostEnvironment environment)
    {
        if (environment.IsDevelopment())
        {
            return;
        }

        var parties = options.AuthorizedParties
            .Where(party => !string.IsNullOrWhiteSpace(party))
            .ToArray();

        if (parties.Length == 0)
        {
            throw new InvalidOperationException(
                "Jwt:AuthorizedParties must contain at least one allowed frontend origin "
                + "in Staging/Production (Clerk azp claim). "
                + $"Environment: {environment.EnvironmentName}.");
        }
    }
}
