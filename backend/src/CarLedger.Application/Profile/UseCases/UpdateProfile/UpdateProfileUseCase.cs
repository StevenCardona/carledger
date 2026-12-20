using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Models.Profile;

namespace CarLedger.Application.Profile.UseCases.UpdateProfile;

public class UpdateProfileUseCase(
    IReadOnlyRepository<User> readUsers,
    IRepository<User> users,
    IUnitOfWork unitOfWork,
    GetProfileUseCase getProfile)
{
    private const int MaxNameLength = 200;
    private static readonly int[] AllowedAlertLeadDays = [5, 10, 15, 20];

    public async Task<Result<ProfileOutput>> ExecuteAsync(Guid actorId, UpdateProfileInput input, CancellationToken cancellationToken)
    {
        string fullName = input.FullName?.Trim() ?? string.Empty;
        if (fullName.Length == 0)
        {
            return Result<ProfileOutput>.Failure(Error.Validation("profile.name_required", "Escribe tu nombre."));
        }

        if (fullName.Length > MaxNameLength)
        {
            return Result<ProfileOutput>.Failure(Error.Validation("profile.name_too_long", "El nombre es demasiado largo."));
        }

        bool isAllowedLeadDays = AllowedAlertLeadDays.Contains(input.AlertLeadDays);
        if (!isAllowedLeadDays)
        {
            return Result<ProfileOutput>.Failure(Error.Validation(
                "profile.invalid_alert_lead_days",
                "Elige 5, 10, 15 o 20 días de aviso."));
        }

        User? user = await readUsers.GetByIdAsync(actorId, cancellationToken);
        if (user is null)
        {
            return Result<ProfileOutput>.Failure(Error.NotFound("profile.not_found", "No encontramos tu perfil."));
        }

        user.FullName = fullName;
        user.AlertLeadDays = input.AlertLeadDays;

        users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        Result<ProfileOutput> profile = await getProfile.ExecuteAsync(actorId, cancellationToken);

        return profile;
    }
}
