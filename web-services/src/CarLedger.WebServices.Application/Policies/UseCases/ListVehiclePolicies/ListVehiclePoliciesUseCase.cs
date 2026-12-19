using CarLedger.WebServices.Application.Policies.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Policies.UseCases.ListVehiclePolicies;

public sealed class ListVehiclePoliciesUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<InsurancePolicy> policyReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IVehicleAccessService vehicleAccessService,
    IValidator<ListVehiclePoliciesInput> validator) : IListVehiclePoliciesUseCase
{
    public async Task<Result<ListVehiclePoliciesOutput>> ExecuteAsync(
        ListVehiclePoliciesInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehiclePoliciesOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListVehiclePoliciesOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (denial is not null)
        {
            return Result<ListVehiclePoliciesOutput>.Failure(denial.Status, denial.Message);
        }

        var policies = await policyReadRepository.ListAsync(
            policy => policy.VehicleId == input.VehicleId,
            cancellationToken);
        var policyIds = policies.Select(policy => policy.Id).ToArray();
        var expenses = policyIds.Length == 0
            ? []
            : await expenseReadRepository.ListAsync(
                expense => expense.PolicyId != null && policyIds.Contains(expense.PolicyId.Value),
                cancellationToken);
        var paidByPolicy = expenses
            .GroupBy(expense => expense.PolicyId!.Value)
            .ToDictionary(group => group.Key, group => group.Sum(expense => expense.Amount.Amount));

        var items = policies
            .OrderByDescending(policy => policy.EndsOn)
            .ThenByDescending(policy => policy.CreatedAt)
            .Select(policy => PolicyMapper.ToItem(policy, paidByPolicy.GetValueOrDefault(policy.Id)))
            .ToArray();

        return Result<ListVehiclePoliciesOutput>.Success(new ListVehiclePoliciesOutput { Items = items });
    }
}