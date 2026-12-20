using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;

/// <summary>
/// Finds the user of a Clerk id, creating it with its fixed "Cliente ocasional" person on the first request (KB §9).
/// If two first requests arrive together, only one insert wins and both get the same user.
/// </summary>
public class GetOrCreateCurrentUserUseCase(
    IReadOnlyRepository<User> readUsers,
    IRepository<User> users,
    IRepository<Person> people,
    IUnitOfWork unitOfWork)
{
    private const string GenericClientName = "Cliente ocasional";

    public async Task<Result<Guid>> ExecuteAsync(string clerkUserId, CancellationToken cancellationToken)
    {
        Guid? existingUserId = await FindUserIdAsync(clerkUserId, cancellationToken);
        if (existingUserId is not null)
        {
            return Result<Guid>.Success(existingUserId.Value);
        }

        User user = new() { ClerkUserId = clerkUserId };
        Person genericClient = new()
        {
            User = user,
            FullName = GenericClientName,
            IsGenericClient = true
        };

        users.Add(user);
        people.Add(genericClient);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            Guid? winnerUserId = await FindUserIdAsync(clerkUserId, cancellationToken);
            if (winnerUserId is null)
            {
                throw;
            }

            return Result<Guid>.Success(winnerUserId.Value);
        }

        return Result<Guid>.Success(user.Id);
    }

    private async Task<Guid?> FindUserIdAsync(string clerkUserId, CancellationToken cancellationToken)
    {
        Guid? userId = await readUsers.Query()
            .Where(user => user.ClerkUserId == clerkUserId)
            .Select(user => (Guid?)user.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return userId;
    }
}
