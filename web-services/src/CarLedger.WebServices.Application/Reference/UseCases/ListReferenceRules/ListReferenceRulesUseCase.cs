using System.Text.Json;
using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Application.Reference.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Reference;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.ListReferenceRules;

public sealed class ListReferenceRulesUseCase(
    IReadOnlyRepository<RegulatoryRule> ruleReadRepository,
    ICachePort cache,
    IValidator<ListReferenceRulesInput> validator) : IListReferenceRulesUseCase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<Result<ListReferenceRulesOutput>> ExecuteAsync(
        ListReferenceRulesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListReferenceRulesOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var asOf = input.AsOf ?? ColombiaCalendar.Today();
        var type = string.IsNullOrWhiteSpace(input.Type) ? null : input.Type.Trim();
        var cacheKey = type is null
            ? CacheKeys.Rules("all", input.CityId)
            : CacheKeys.Rules(type, input.CityId);

        // Cache only the common filter shape (type + city); class/asOf still filter in memory.
        CachedRulesPayload? cached = null;
        if (input.VehicleClassId is null && input.AsOf is null)
        {
            cached = await cache.GetAsync<CachedRulesPayload>(cacheKey, cancellationToken);
        }

        IReadOnlyList<RegulatoryRuleItem> items;
        if (cached is not null)
        {
            items = cached.Items;
        }
        else
        {
            var rules = await ruleReadRepository.ListAsync(
                rule =>
                    rule.ApprovedAt != null
                    && (type == null || rule.RuleType == type)
                    && (input.CityId == null || rule.CityId == input.CityId),
                cancellationToken);

            items = rules
                .Where(rule =>
                    rule.ValidFrom <= asOf
                    && (rule.ValidTo is null || rule.ValidTo >= asOf)
                    && (input.VehicleClassId is null || rule.VehicleClassId == input.VehicleClassId))
                .OrderBy(rule => rule.RuleType, StringComparer.Ordinal)
                .ThenByDescending(rule => rule.ValidFrom)
                .Select(Map)
                .ToArray();

            if (input.VehicleClassId is null && input.AsOf is null)
            {
                await cache.SetAsync(
                    cacheKey,
                    new CachedRulesPayload { Items = items },
                    CacheKeys.RulesTtl,
                    cancellationToken);
            }
        }

        if (input.VehicleClassId is not null || input.AsOf is not null)
        {
            items = items
                .Where(item =>
                    item.ValidFrom <= asOf
                    && (item.ValidTo is null || item.ValidTo >= asOf)
                    && (input.VehicleClassId is null || item.VehicleClassId == input.VehicleClassId))
                .ToArray();
        }

        return Result<ListReferenceRulesOutput>.Success(
            new ListReferenceRulesOutput { Items = items });
    }

    private static RegulatoryRuleItem Map(RegulatoryRule rule) =>
        new()
        {
            Id = rule.Id,
            Type = rule.RuleType,
            CityId = rule.CityId,
            DepartmentId = rule.DepartmentId,
            VehicleClassId = rule.VehicleClassId,
            ServiceTypeId = rule.ServiceTypeId,
            Params = ParseParams(rule.ParametersJson),
            ValidFrom = rule.ValidFrom,
            ValidTo = rule.ValidTo,
            Source = rule.SourceUrl
        };

    private static object ParseParams(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
            return JsonSerializer.Deserialize<object>(document.RootElement.GetRawText(), JsonOptions)
                   ?? new Dictionary<string, object>();
        }
        catch (JsonException)
        {
            return new Dictionary<string, string> { ["raw"] = json };
        }
    }

    private sealed class CachedRulesPayload
    {
        public IReadOnlyList<RegulatoryRuleItem> Items { get; init; } = [];
    }
}
