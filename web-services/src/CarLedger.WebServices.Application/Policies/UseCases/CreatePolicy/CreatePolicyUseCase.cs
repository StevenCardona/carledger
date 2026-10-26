using CarLedger.WebServices.Application.Policies.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.CreatePolicy;

/// <summary>
/// Creates a policy and, in the same transaction, the pending item that reminds its renewal:
/// concept <c>soat</c> for SOAT policies, <c>insurance</c> otherwise, due on <c>endsOn</c>,
/// repeating every 12 months (design B-05).
/// </summary>
public sealed class CreatePolicyUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<InsurancePolicy> policyRepository,
    IRepository<PendingItem> pendingItemRepository,
    IRepository<Provider> providerRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<CreatePolicyInput> validator) : ICreatePolicyUseCase
{
    public async Task<Result<CreatePolicyOutput>> ExecuteAsync(
        CreatePolicyInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreatePolicyOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<CreatePolicyOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.EditVehicle,
            cancellationToken);
        if (denial is not null)
        {
            return Result<CreatePolicyOutput>.Failure(denial.Status, denial.Message);
        }

        var policy = new InsurancePolicy
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            Status = InsurancePolicyStatuses.Active,
            CreatedByUserId = profile.Data.Id
        };
        var rule = await PolicyWriter.ApplyAsync(
            policy,
            input,
            providerRepository,
            profile.Data.CityId,
            profile.Data.Id,
            cancellationToken);
        if (rule is not null)
        {
            return Result<CreatePolicyOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        var pending = new PendingItem
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            ConceptCode = policy.PolicyType == InsurancePolicyTypes.Soat
                ? ExpenseConceptCodes.Soat
                : ExpenseConceptCodes.Insurance,
            Title = null,
            DueDate = policy.EndsOn,
            RepeatEveryMonths = 12,
            NotifyDaysBefore = PendingItemDefaults.NotifyDaysBefore,
            NotifyKmBefore = PendingItemDefaults.NotifyKmBefore,
            Status = PendingItemStatuses.Pending,
            CreatedByUserId = profile.Data.Id
        };

        policyRepository.Add(policy);
        pendingItemRepository.Add(pending);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreatePolicyOutput>.Success(new CreatePolicyOutput
        {
            Policy = PolicyMapper.ToItem(policy, 0m),
            PendingItemId = pending.Id
        });
    }
}