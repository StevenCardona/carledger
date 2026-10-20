using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;

public sealed class UpdateCurrentUserUseCase(
    IRepository<User> userRepository,
    IReadOnlyRepository<City> cityReadRepository,
    IUnitOfWork unitOfWork,
    IValidator<UpdateCurrentUserInput> validator) : IUpdateCurrentUserUseCase
{
    public async Task<Result<UserProfileOutput>> ExecuteAsync(
        UpdateCurrentUserInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            var messages = validation.Errors
                .Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage))
                .ToArray();
            return Result<UserProfileOutput>.Failure(ResultStatus.ValidationError, messages);
        }

        var city = await cityReadRepository.GetByIdAsync(input.CityId, cancellationToken);
        if (city is null)
        {
            return Result<UserProfileOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("CITY_NOT_FOUND", "City was not found."));
        }

        var matches = await userRepository.ListAsync(
            user => user.ClerkUserId == input.ClerkUserId,
            cancellationToken);
        var listed = matches.FirstOrDefault();

        User user;
        if (listed is null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                ClerkUserId = input.ClerkUserId,
                Email = NormalizeOptional(input.Email),
                DisplayName = NormalizeOptional(input.DisplayName),
                CountryCode = "CO"
            };
            userRepository.Add(user);
        }
        else
        {
            var tracked = await userRepository.GetByIdAsync(listed.Id, cancellationToken);
            if (tracked is null)
            {
                return Result<UserProfileOutput>.Failure(
                    ResultStatus.Error,
                    new Message("USER_NOT_FOUND", "Domain user was not found."));
            }

            user = tracked;
            if (!string.IsNullOrWhiteSpace(input.Email))
            {
                user.Email = input.Email.Trim();
            }

            if (!string.IsNullOrWhiteSpace(input.DisplayName))
            {
                user.DisplayName = input.DisplayName.Trim();
            }
        }

        user.CityId = input.CityId;
        user.Phone = NormalizeOptional(input.Phone);
        user.DataConsentGranted = true;
        user.DataConsentGrantedAt = DateTimeOffset.UtcNow;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        if (listed is not null)
        {
            userRepository.Update(user);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(user));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
