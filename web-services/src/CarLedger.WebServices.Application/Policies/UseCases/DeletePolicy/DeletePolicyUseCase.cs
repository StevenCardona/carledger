using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.DeletePolicy;

/// <summary>Soft-deletes a policy. Linked expenses keep their history; the renewal pending item is untouched.</summary>
public sealed class DeletePolicyUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<InsurancePolicy> policyRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<DeletePolicyInput> validator) : IDeletePolicyUseCase
{
    public async Task<Result<DeletePolicyOutput>> ExecuteAsync(
        DeletePolicyInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeletePolicyOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<DeletePolicyOutput>.Failure(profile.Status, profile.Messages);
        }

        var policy = await policyRepository.GetByIdAsync(input.PolicyId, cancellationToken);
        if (policy is null)
        {
            return NotFound();
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            policy.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.EditVehicle,
            cancellationToken);
        if (denial is not null)
        {
            return denial.Status == ResultStatus.NotFound
                ? NotFound()
                : Result<DeletePolicyOutput>.Failure(denial.Status, denial.Message);
        }

        policyRepository.Remove(policy);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<DeletePolicyOutput>.Success(new DeletePolicyOutput { PolicyId = policy.Id });
    }

    private static Result<DeletePolicyOutput> NotFound() =>
        Result<DeletePolicyOutput>.Failure(
            ResultStatus.NotFound,
            new Message("POLICY_NOT_FOUND", "Policy was not found."));
}