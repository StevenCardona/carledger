using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;

public interface IUpdateCurrentUserUseCase
{
    Task<Result<UserProfileOutput>> ExecuteAsync(
        UpdateCurrentUserInput input,
        CancellationToken cancellationToken);
}
