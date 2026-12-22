using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.AcceptConsent;
using CarLedger.Application.Profile.UseCases.DeleteAccount;
using CarLedger.Application.Profile.UseCases.GetProfile;
using CarLedger.Application.Profile.UseCases.UpdateProfile;
using CarLedger.Application.Shared.Results;
using CarLedger.WebApi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebApi.Profile;

[Route("api/profile")]
public class ProfileController(
    GetProfileUseCase getProfile,
    UpdateProfileUseCase updateProfile,
    AcceptConsentUseCase acceptConsent,
    DeleteAccountUseCase deleteAccount) : ApiController
{
    /// <summary>
    /// Deletes the account: everything is hidden at once; files and personal data are erased after
    /// AccountDeletion:RetentionDays. The app signs the user out afterwards.
    /// </summary>
    [HttpDelete]
    public async Task<IActionResult> Delete(CancellationToken cancellationToken)
    {
        await deleteAccount.ExecuteAsync(CurrentUserId, cancellationToken);

        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        Result<ProfileOutput> result = await getProfile.ExecuteAsync(CurrentUserId, cancellationToken);

        return FromResult(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileInput input, CancellationToken cancellationToken)
    {
        Result<ProfileOutput> result = await updateProfile.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return FromResult(result);
    }

    [HttpPost("consent")]
    public async Task<IActionResult> AcceptConsent(AcceptConsentInput input, CancellationToken cancellationToken)
    {
        Result<ProfileOutput> result = await acceptConsent.ExecuteAsync(CurrentUserId, input, cancellationToken);

        return FromResult(result);
    }
}
