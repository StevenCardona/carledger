using CarLedger.WebServices.Application.Users.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;

public sealed class UpdateCurrentUserUseCase(
    IDomainUserStore domainUserStore,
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
                new Message("CITY_NOT_FOUND", "La ciudad no existe."));
        }

        var ensured = await domainUserStore.EnsureAsync(
            input.ClerkUserId,
            input.Email,
            input.DisplayName,
            cancellationToken);

        var user = await userRepository.GetByIdAsync(ensured.Id, cancellationToken);
        if (user is null)
        {
            return Result<UserProfileOutput>.Failure(
                ResultStatus.Error,
                new Message("USER_NOT_FOUND", "No se encontró el usuario de dominio."));
        }

        if (!string.IsNullOrWhiteSpace(input.Email))
        {
            user.Email = input.Email.Trim();
        }

        if (!string.IsNullOrWhiteSpace(input.DisplayName))
        {
            user.DisplayName = input.DisplayName.Trim();
        }

        user.CityId = input.CityId;
        user.Phone = NormalizeOptional(input.Phone);
        user.DataConsentGranted = true;
        user.DataConsentGrantedAt = DateTimeOffset.UtcNow;
        user.ConsentVersion = ConsentVersions.Current;
        user.ConsentAggregateAt = input.ConsentAggregateGranted
            ? DateTimeOffset.UtcNow
            : null;
        user.UpdatedAt = DateTimeOffset.UtcNow;

        userRepository.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<UserProfileOutput>.Success(UserProfileMapper.ToOutput(user));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
