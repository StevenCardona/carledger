using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Profile;

namespace CarLedger.Application.Profile.UseCases.DeleteAccount;

/// <summary>
/// Deletes the acting user's account: it is soft-deleted, so every vehicle, person, movement and document disappears at
/// once (everything is read through the user's id). Anonymisation and file deletion come after the retention period.
/// </summary>
public class DeleteAccountUseCase(IRepository<User> users, IUnitOfWork unitOfWork)
{
    public async Task ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        User? user = await users.GetByIdAsync(actorId, cancellationToken);
        if (user is null)
        {
            return;
        }

        user.ClerkUserId = DeletedAccount.DeletedPrefix + user.Id;
        users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
