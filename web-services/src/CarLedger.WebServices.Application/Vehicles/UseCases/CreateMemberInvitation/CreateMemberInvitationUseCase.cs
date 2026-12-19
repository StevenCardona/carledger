using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateMemberInvitation;

public sealed class CreateMemberInvitationUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleMember> memberRepository,
    IVehicleAccessService vehicleAccessService,
    IUnitOfWork unitOfWork,
    IValidator<CreateMemberInvitationInput> validator) : ICreateMemberInvitationUseCase
{
    private static readonly TimeSpan InviteTtl = TimeSpan.FromDays(7);

    public async Task<Result<CreateMemberInvitationOutput>> ExecuteAsync(
        CreateMemberInvitationInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateMemberInvitationOutput>.Failure(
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
            return Result<CreateMemberInvitationOutput>.Failure(profile.Status, profile.Messages);
        }

        var access = await vehicleAccessService.GetAccessAsync(
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (access is null)
        {
            return Result<CreateMemberInvitationOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var role = VehicleMemberRoles.Normalize(input.Role);
        if (!IVehicleAccessService.CanInviteRole(access.Role, role))
        {
            return Result<CreateMemberInvitationOutput>.Failure(
                ResultStatus.Forbidden,
                new Message("INVITE_FORBIDDEN", "You cannot invite with that role."));
        }

        var rawToken = InviteToken.CreateRaw();
        var expiresAt = DateTimeOffset.UtcNow.Add(InviteTtl);
        var member = new VehicleMember
        {
            Id = Guid.NewGuid(),
            VehicleId = input.VehicleId,
            UserId = null,
            Role = role,
            Status = VehicleMemberStatuses.Pending,
            InviteTokenHash = InviteToken.Hash(rawToken),
            InviteExpiresAt = expiresAt,
            InvitedByUserId = profile.Data.Id
        };

        memberRepository.Add(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateMemberInvitationOutput>.Success(new CreateMemberInvitationOutput
        {
            MemberId = member.Id,
            InviteToken = rawToken,
            InviteUrl = $"/invitations/{rawToken}/accept",
            ExpiresAt = expiresAt
        });
    }
}
