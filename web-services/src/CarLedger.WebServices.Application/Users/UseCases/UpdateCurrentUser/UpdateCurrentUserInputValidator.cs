using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.UpdateCurrentUser;

public sealed class UpdateCurrentUserInputValidator : AbstractValidator<UpdateCurrentUserInput>
{
    public UpdateCurrentUserInputValidator()
    {
        RuleFor(x => x.ClerkUserId)
            .NotEmpty()
            .MaximumLength(128);

        RuleFor(x => x.CityId)
            .NotEmpty()
            .WithErrorCode("CITY_REQUIRED")
            .WithMessage("La ciudad es obligatoria.");

        RuleFor(x => x.DataConsentGranted)
            .Equal(true)
            .WithErrorCode("CONSENT_REQUIRED")
            .WithMessage(
                "Debes aceptar el tratamiento de tus datos personales según la política de privacidad.");

        RuleFor(x => x.Phone)
            .MaximumLength(40)
            .Matches(@"^[\d\s+\-().]{7,40}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithErrorCode("PHONE_INVALID")
            .WithMessage("El formato del teléfono no es válido.");
    }
}
