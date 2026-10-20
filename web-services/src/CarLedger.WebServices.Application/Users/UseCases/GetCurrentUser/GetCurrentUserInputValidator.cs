using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;

public sealed class GetCurrentUserInputValidator : AbstractValidator<GetCurrentUserInput>
{
    public GetCurrentUserInputValidator()
    {
        RuleFor(x => x.ClerkUserId)
            .NotEmpty()
            .MaximumLength(128);
    }
}
