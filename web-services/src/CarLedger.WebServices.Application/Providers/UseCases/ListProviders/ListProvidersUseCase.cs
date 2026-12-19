using CarLedger.WebServices.Application.Providers.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.Providers;
using FluentValidation;

namespace CarLedger.WebServices.Application.Providers.UseCases.ListProviders;

public sealed class ListProvidersUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<Provider> providerReadRepository,
    IValidator<ListProvidersInput> validator) : IListProvidersUseCase
{
    private const int MaxSuggestions = 8;

    public async Task<Result<ListProvidersOutput>> ExecuteAsync(
        ListProvidersInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListProvidersOutput>.Failure(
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
            return Result<ListProvidersOutput>.Failure(profile.Status, profile.Messages);
        }

        var type = string.IsNullOrWhiteSpace(input.Type) ? null : ProviderTypes.Normalize(input.Type);
        var q = ProviderNameNormalizer.Normalize(input.Q);
        var cityId = input.CityId ?? profile.Data!.CityId;

        var providers = await providerReadRepository.ListAsync(
            provider =>
                provider.Status == ProviderStatuses.Active
                && (type == null || provider.Type == type)
                && (cityId == null || provider.CityId == null || provider.CityId == cityId)
                && (q.Length == 0 || provider.NormalizedName.Contains(q)),
            cancellationToken);

        var items = providers
            .OrderBy(provider => provider.NormalizedName, StringComparer.Ordinal)
            .Take(MaxSuggestions)
            .Select(provider => new ProviderItem
            {
                Id = provider.Id,
                Type = provider.Type,
                Name = provider.Name,
                CityId = provider.CityId,
                Status = provider.Status
            })
            .ToArray();

        return Result<ListProvidersOutput>.Success(new ListProvidersOutput { Items = items });
    }
}
