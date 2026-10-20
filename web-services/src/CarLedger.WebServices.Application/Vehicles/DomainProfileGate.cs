using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>
/// Resolves the domain user for Clerk subject and rejects incomplete profiles.
/// Does not create users (no JIT).
/// </summary>
internal static class DomainProfileGate
{
    public static async Task<Result<User>> RequireCompleteProfileAsync(
        IReadOnlyRepository<User> userReadRepository,
        string clerkUserId,
        CancellationToken cancellationToken)
    {
        var matches = await userReadRepository.ListAsync(
            user => user.ClerkUserId == clerkUserId,
            cancellationToken);
        var user = matches.FirstOrDefault();

        if (user is null || !user.IsProfileComplete())
        {
            return Result<User>.Failure(
                ResultStatus.Forbidden,
                new Message(
                    "PROFILE_INCOMPLETE",
                    "Complete the domain profile before using vehicle routes."));
        }

        return Result<User>.Success(user);
    }
}
