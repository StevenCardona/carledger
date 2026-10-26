using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.Vehicles.Access.Models;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.AcceptMemberInvitation;

public sealed class AcceptMemberInvitationUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IRepository<VehicleMember> memberRepository,
    IUnitOfWork unitOfWork,
    IValidator<AcceptMemberInvitationInput> validator) : IAcceptMemberInvitationUseCase
{
    public async Task<Result<AcceptMemberInvitationOutput>> ExecuteAsync(
        AcceptMemberInvitationInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<AcceptMemberInvitationOutput>.Failure(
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
            return Result<AcceptMemberInvitationOutput>.Failure(profile.Status, profile.Messages);
        }

        var hash = InviteToken.Hash(input.Token);
        var matches = await memberRepository.ListAsync(
            member =>
                member.InviteTokenHash == hash
                && member.Status == VehicleMemberStatuses.Pending,
            cancellationToken);
        var member = matches.FirstOrDefault();
        if (member is null)
        {
            return Result<AcceptMemberInvitationOutput>.Failure(
                ResultStatus.NotFound,
                new Message("INVITE_NOT_FOUND", "Invitation was not found or already used."));
        }

        if (member.InviteExpiresAt is null || member.InviteExpiresAt < DateTimeOffset.UtcNow)
        {
            return Result<AcceptMemberInvitationOutput>.Failure(
                ResultStatus.UnprocessableEntity,
                new Message("INVITE_EXPIRED", "La invitación ya venció."));
        }

        var existing = await memberRepository.ListAsync(
            m =>
                m.VehicleId == member.VehicleId
                && m.UserId == profile.Data!.Id
                && m.Status == VehicleMemberStatuses.Active,
            cancellationToken);
        if (existing.Count > 0)
        {
            return Result<AcceptMemberInvitationOutput>.Failure(
                ResultStatus.Conflict,
                new Message("ALREADY_MEMBER", "Ya tienes acceso a este vehículo."));
        }

        member.UserId = profile.Data!.Id;
        member.Status = VehicleMemberStatuses.Active;
        member.AcceptedAt = DateTimeOffset.UtcNow;
        member.InviteTokenHash = null;
        member.InviteExpiresAt = null;
        memberRepository.Update(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<AcceptMemberInvitationOutput>.Success(new AcceptMemberInvitationOutput
        {
            Member = new VehicleMemberItem
            {
                Id = member.Id,
                VehicleId = member.VehicleId,
                UserId = member.UserId,
                DisplayName = profile.Data.DisplayName,
                Email = profile.Data.Email,
                Role = member.Role,
                Status = member.Status,
                InviteExpiresAt = null,
                AcceptedAt = member.AcceptedAt
            }
        });
    }
}
