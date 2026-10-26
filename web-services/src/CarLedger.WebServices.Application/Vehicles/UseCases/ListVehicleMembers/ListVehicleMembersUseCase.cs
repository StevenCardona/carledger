using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.Vehicles.Access.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;

public sealed class ListVehicleMembersUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleMember> memberReadRepository,
    IVehicleAccessService vehicleAccessService,
    IValidator<ListVehicleMembersInput> validator) : IListVehicleMembersUseCase
{
    public async Task<Result<ListVehicleMembersOutput>> ExecuteAsync(
        ListVehicleMembersInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListVehicleMembersOutput>.Failure(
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
            return Result<ListVehicleMembersOutput>.Failure(profile.Status, profile.Messages);
        }

        var canView = await vehicleAccessService.CanAsync(
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (!canView)
        {
            return Result<ListVehicleMembersOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var members = await memberReadRepository.ListAsync(
            member =>
                member.VehicleId == input.VehicleId
                && member.Status != VehicleMemberStatuses.Revoked,
            cancellationToken);

        var userIds = members
            .Where(member => member.UserId is not null)
            .Select(member => member.UserId!.Value)
            .Distinct()
            .ToArray();
        var users = userIds.Length == 0
            ? Array.Empty<User>()
            : await userReadRepository.ListAsync(user => userIds.Contains(user.Id), cancellationToken);
        var userById = users.ToDictionary(user => user.Id);

        var items = members
            .OrderBy(member => RoleOrder(member.Role))
            .ThenBy(member => member.CreatedAt)
            .Select(member =>
            {
                userById.TryGetValue(member.UserId ?? Guid.Empty, out var user);
                return new VehicleMemberItem
                {
                    Id = member.Id,
                    VehicleId = member.VehicleId,
                    UserId = member.UserId,
                    DisplayName = user?.DisplayName,
                    Email = user?.Email,
                    Role = member.Role,
                    Status = member.Status,
                    InviteExpiresAt = member.InviteExpiresAt,
                    AcceptedAt = member.AcceptedAt
                };
            })
            .ToArray();

        return Result<ListVehicleMembersOutput>.Success(
            new ListVehicleMembersOutput { Items = items });
    }

    private static int RoleOrder(string role) =>
        VehicleMemberRoles.Normalize(role) switch
        {
            VehicleMemberRoles.Owner => 0,
            VehicleMemberRoles.Admin => 1,
            VehicleMemberRoles.Collaborator => 2,
            _ => 3
        };
}
