using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Reference;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.ApproveReferenceRule;

public sealed class ApproveReferenceRuleUseCase(
    IRepository<RegulatoryRule> ruleRepository,
    IUnitOfWork unitOfWork,
    ICachePort cache,
    IValidator<ApproveReferenceRuleInput> validator) : IApproveReferenceRuleUseCase
{
    public async Task<Result<ApproveReferenceRuleOutput>> ExecuteAsync(
        ApproveReferenceRuleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ApproveReferenceRuleOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var rule = await ruleRepository.GetByIdAsync(input.RuleId, cancellationToken);
        if (rule is null)
        {
            return Result<ApproveReferenceRuleOutput>.Failure(
                ResultStatus.NotFound,
                new Message("RULE_NOT_FOUND", "La regla no existe."));
        }

        if (rule.ApprovedAt is not null)
        {
            return Result<ApproveReferenceRuleOutput>.Success(
                new ApproveReferenceRuleOutput
                {
                    Id = rule.Id,
                    Type = rule.RuleType,
                    ApprovedAt = rule.ApprovedAt.Value
                });
        }

        var predecessors = await ruleRepository.ListAsync(
            existing =>
                existing.Id != rule.Id
                && existing.ApprovedAt != null
                && existing.RuleType == rule.RuleType
                && existing.CityId == rule.CityId
                && existing.DepartmentId == rule.DepartmentId
                && existing.VehicleClassId == rule.VehicleClassId
                && existing.ServiceTypeId == rule.ServiceTypeId
                && existing.ValidTo == null,
            cancellationToken);

        var closeOn = rule.ValidFrom.AddDays(-1);
        foreach (var previous in predecessors)
        {
            var tracked = await ruleRepository.GetByIdAsync(previous.Id, cancellationToken);
            if (tracked is null || tracked.ValidTo is not null)
            {
                continue;
            }

            tracked.ValidTo = closeOn < tracked.ValidFrom ? tracked.ValidFrom : closeOn;
            tracked.UpdatedAt = DateTimeOffset.UtcNow;
            ruleRepository.Update(tracked);
        }

        var approvedAt = DateTimeOffset.UtcNow;
        rule.ApprovedAt = approvedAt;
        rule.ApprovedBy = string.IsNullOrWhiteSpace(input.ApprovedBy)
            ? "reference-api-key"
            : input.ApprovedBy.Trim();
        rule.UpdatedAt = approvedAt;
        ruleRepository.Update(rule);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await cache.RemoveByPatternAsync(CacheKeys.RulesPattern(), cancellationToken);
        await cache.RemoveByPatternAsync(CacheKeys.RulesPattern(rule.RuleType), cancellationToken);

        return Result<ApproveReferenceRuleOutput>.Success(
            new ApproveReferenceRuleOutput
            {
                Id = rule.Id,
                Type = rule.RuleType,
                ApprovedAt = approvedAt
            });
    }
}
