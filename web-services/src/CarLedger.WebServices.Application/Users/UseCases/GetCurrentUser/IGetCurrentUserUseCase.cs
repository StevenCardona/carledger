using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;

public interface IGetCurrentUserUseCase
{
    Task<Result<UserProfileOutput>> ExecuteAsync(
        GetCurrentUserInput input,
        CancellationToken cancellationToken);
}
