using CarLedger.WebServices.Application.Policies.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Entities.Providers;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.UpdatePolicy;

public sealed class UpdatePolicyUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<InsurancePolicy> policyRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IRepository<Provider> providerRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<UpdatePolicyInput> validator) : IUpdatePolicyUseCase
{
    public async Task<Result<UpdatePolicyOutput>> ExecuteAsync(
        UpdatePolicyInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdatePolicyOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<UpdatePolicyOutput>.Failure(profile.Status, profile.Messages);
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
            // A hidden vehicle must look like a missing policy.
            return denial.Status == ResultStatus.NotFound
                ? NotFound()
                : Result<UpdatePolicyOutput>.Failure(denial.Status, denial.Message);
        }

        var rule = await PolicyWriter.ApplyAsync(
            policy,
            input,
            providerRepository,
            profile.Data.CityId,
            profile.Data.Id,
            cancellationToken);
        if (rule is not null)
        {
            return Result<UpdatePolicyOutput>.Failure(ResultStatus.UnprocessableEntity, rule);
        }

        if (!string.IsNullOrWhiteSpace(input.Status))
        {
            policy.Status = InsurancePolicyStatuses.Normalize(input.Status);
        }

        policyRepository.Update(policy);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var expenses = await expenseReadRepository.ListAsync(
            expense => expense.PolicyId == policy.Id,
            cancellationToken);

        return Result<UpdatePolicyOutput>.Success(new UpdatePolicyOutput
        {
            Policy = PolicyMapper.ToItem(policy, expenses.Sum(expense => expense.Amount.Amount))
        });
    }

    private static Result<UpdatePolicyOutput> NotFound() =>
        Result<UpdatePolicyOutput>.Failure(
            ResultStatus.NotFound,
            new Message("POLICY_NOT_FOUND", "Policy was not found."));
}