using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.RevokeVehicleMember;

public sealed class RevokeVehicleMemberUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleMember> memberRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<RevokeVehicleMemberInput> validator) : IRevokeVehicleMemberUseCase
{
    public async Task<Result<RevokeVehicleMemberOutput>> ExecuteAsync(
        RevokeVehicleMemberInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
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
            return Result<RevokeVehicleMemberOutput>.Failure(profile.Status, profile.Messages);
        }

        var access = await vehicleAccessService.GetAccessAsync(
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (access is null)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var member = await memberRepository.GetByIdAsync(input.MemberId, cancellationToken);
        if (member is null
            || member.VehicleId != input.VehicleId
            || member.Status == VehicleMemberStatuses.Revoked)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
                ResultStatus.NotFound,
                new Message("MEMBER_NOT_FOUND", "Member was not found."));
        }

        if (member.Role == VehicleMemberRoles.Owner)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("OWNER_IMMUTABLE", "No se puede quitar al propietario."));
        }

        if (!IVehicleAccessService.CanInviteRole(access.Role, member.Role)
            && access.Role != VehicleMemberRoles.Owner)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
                ResultStatus.Forbidden,
                new Message("REVOKE_FORBIDDEN", "You cannot revoke that member."));
        }

        if (access.Role == VehicleMemberRoles.Admin
            && member.Role is VehicleMemberRoles.Admin or VehicleMemberRoles.Owner)
        {
            return Result<RevokeVehicleMemberOutput>.Failure(
                ResultStatus.Forbidden,
                new Message("REVOKE_FORBIDDEN", "You cannot revoke that member."));
        }

        member.Status = VehicleMemberStatuses.Revoked;
        member.RevokedAt = DateTimeOffset.UtcNow;
        member.InviteTokenHash = null;
        memberRepository.Update(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RevokeVehicleMemberOutput>.Success(
            new RevokeVehicleMemberOutput { MemberId = member.Id });
    }
}
