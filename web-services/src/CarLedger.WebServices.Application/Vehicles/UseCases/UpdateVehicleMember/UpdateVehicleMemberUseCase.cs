using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.Vehicles.Access.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.UpdateVehicleMember;

public sealed class UpdateVehicleMemberUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleMember> memberRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<UpdateVehicleMemberInput> validator) : IUpdateVehicleMemberUseCase
{
    public async Task<Result<UpdateVehicleMemberOutput>> ExecuteAsync(
        UpdateVehicleMemberInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<UpdateVehicleMemberOutput>.Failure(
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
            return Result<UpdateVehicleMemberOutput>.Failure(profile.Status, profile.Messages);
        }

        var access = await vehicleAccessService.GetAccessAsync(
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (access is null)
        {
            return Result<UpdateVehicleMemberOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var role = VehicleMemberRoles.Normalize(input.Role);
        if (!IVehicleAccessService.CanInviteRole(access.Role, role))
        {
            return Result<UpdateVehicleMemberOutput>.Failure(
                ResultStatus.Forbidden,
                new Message("ROLE_CHANGE_FORBIDDEN", "You cannot assign that role."));
        }

        var member = await memberRepository.GetByIdAsync(input.MemberId, cancellationToken);
        if (member is null
            || member.VehicleId != input.VehicleId
            || member.Status == VehicleMemberStatuses.Revoked)
        {
            return Result<UpdateVehicleMemberOutput>.Failure(
                ResultStatus.NotFound,
                new Message("MEMBER_NOT_FOUND", "Member was not found."));
        }

        if (member.Role == VehicleMemberRoles.Owner)
        {
            return Result<UpdateVehicleMemberOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("OWNER_IMMUTABLE", "No se puede cambiar el rol del propietario."));
        }

        member.Role = role;
        memberRepository.Update(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        User? user = null;
        if (member.UserId is not null)
        {
            user = await userReadRepository.GetByIdAsync(member.UserId.Value, cancellationToken);
        }

        return Result<UpdateVehicleMemberOutput>.Success(new UpdateVehicleMemberOutput
        {
            Member = new VehicleMemberItem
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
            }
        });
    }
}
