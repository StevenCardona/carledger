using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Models.Profile;
using Microsoft.Extensions.Options;

namespace CarLedger.Application.Profile.UseCases.AcceptConsent;

public class AcceptConsentUseCase(
    IReadOnlyRepository<User> readUsers,
    IRepository<User> users,
    IUnitOfWork unitOfWork,
    GetProfileUseCase getProfile,
    IOptions<ProfileSettings> settings)
{
    public async Task<Result<ProfileOutput>> ExecuteAsync(Guid actorId, AcceptConsentInput input, CancellationToken cancellationToken)
    {
        string currentVersion = settings.Value.ConsentVersion;
        if (input.Version != currentVersion)
        {
            return Result<ProfileOutput>.Failure(Error.Validation(
                "profile.invalid_consent_version",
                "El texto de consentimiento cambió. Léelo de nuevo y acéptalo."));
        }

        User? user = await readUsers.GetByIdAsync(actorId, cancellationToken);
        if (user is null)
        {
            return Result<ProfileOutput>.Failure(Error.NotFound("profile.not_found", "No encontramos tu perfil."));
        }

        user.ConsentAcceptedAt = DateTimeOffset.UtcNow;
        user.ConsentVersion = currentVersion;

        users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        Result<ProfileOutput> profile = await getProfile.ExecuteAsync(actorId, cancellationToken);

        return profile;
    }
}
