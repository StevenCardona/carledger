using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Profile;

namespace CarLedger.Application.Profile.UseCases.GetProfile;

public class GetProfileUseCase(IReadOnlyRepository<User> users, IReadOnlyRepository<Document> documents)
{
    public async Task<Result<ProfileOutput>> ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        User? user = await users.GetByIdAsync(actorId, cancellationToken);
        if (user is null)
        {
            return Result<ProfileOutput>.Failure(Error.NotFound("profile.not_found", "No encontramos tu perfil."));
        }

        bool hasIdCard = await documents.AnyAsync(
            document => document.OwnerType == DocumentOwnerType.User
                && document.OwnerId == actorId
                && document.Type == DocumentType.IdentityCard
                && document.IsCurrent,
            cancellationToken);

        ProfileOutput output = ProfileOutput.From(user, hasIdCard);

        return Result<ProfileOutput>.Success(output);
    }
}
