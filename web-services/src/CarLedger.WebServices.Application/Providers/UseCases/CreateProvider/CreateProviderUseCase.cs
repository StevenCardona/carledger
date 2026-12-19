using CarLedger.WebServices.Application.Providers.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Providers.UseCases.CreateProvider;

public sealed class CreateProviderUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<Provider> providerRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateProviderInput> validator) : ICreateProviderUseCase
{
    public async Task<Result<CreateProviderOutput>> ExecuteAsync(
        CreateProviderInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateProviderOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreateProviderOutput>.Failure(profile.Status, profile.Messages);
        }

        var cityId = input.CityId ?? profile.Data!.CityId;
        var provider = await ProviderResolver.ResolveAsync(
            providerRepository,
            providerId: null,
            providerName: input.Name,
            type: ProviderTypes.Normalize(input.Type),
            cityId: cityId,
            createdByUserId: profile.Data!.Id,
            cancellationToken);

        if (provider is null)
        {
            return Result<CreateProviderOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("NAME_REQUIRED", "name is required."));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateProviderOutput>.Success(new CreateProviderOutput
        {
            Provider = new ProviderItem
            {
                Id = provider.Id,
                Type = provider.Type,
                Name = provider.Name,
                CityId = provider.CityId,
                Status = provider.Status
            }
        });
    }
}
