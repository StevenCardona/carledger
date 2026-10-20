using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;

public sealed class GetCurrentUserUseCase(
    IRepository<User> userRepository,
    IUnitOfWork unitOfWork,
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

        var existing = await FindByClerkUserIdAsync(input.ClerkUserId, cancellationToken);
        if (existing is not null)
        {
            return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(existing));
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            ClerkUserId = input.ClerkUserId,
            Email = NormalizeOptional(input.Email),
            DisplayName = NormalizeOptional(input.DisplayName),
            CountryCode = "CO"
        };

        userRepository.Add(user);

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (IsUniqueViolation(ex))
        {
            var raced = await FindByClerkUserIdAsync(input.ClerkUserId, cancellationToken);
            if (raced is null)
            {
                return Result<UserProfileOutput>.Failure(
                    ResultStatus.Error,
                    new Message("USER_JIT_FAILED", "Could not resolve domain user."));
            }

            return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(raced));
        }

        return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(user));
    }

    private async Task<User?> FindByClerkUserIdAsync(
        string clerkUserId,
        CancellationToken cancellationToken)
    {
        var matches = await userRepository.ListAsync(
            user => user.ClerkUserId == clerkUserId,
            cancellationToken);
        return matches.FirstOrDefault();
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsUniqueViolation(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var message = current.Message;
            if (message.Contains("23505", StringComparison.Ordinal)
                || message.Contains("unique", StringComparison.OrdinalIgnoreCase)
                || message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
