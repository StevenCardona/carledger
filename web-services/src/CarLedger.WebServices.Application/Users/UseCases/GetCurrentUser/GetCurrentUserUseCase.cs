using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;

public sealed class GetCurrentUserUseCase(
    IDomainUserStore domainUserStore,
    IValidator<GetCurrentUserInput> validator) : IGetCurrentUserUseCase
{
    public async Task<Result<UserProfileOutput>> ExecuteAsync(
        GetCurrentUserInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            var messages = validation.Errors
                .Select(error => new Message(error.ErrorCode, error.ErrorMessage))
                .ToArray();
            return Result<UserProfileOutput>.Failure(ResultStatus.ValidationError, messages);
        }

        var user = await domainUserStore.EnsureAsync(
            input.ClerkUserId,
            input.Email,
            input.DisplayName,
            cancellationToken);

        return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(user));
    }
}
