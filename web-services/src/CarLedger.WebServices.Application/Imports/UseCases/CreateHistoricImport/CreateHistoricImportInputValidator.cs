using FluentValidation;

namespace CarLedger.WebServices.Application.Imports.UseCases.CreateHistoricImport;

public sealed class CreateHistoricImportInputValidator : AbstractValidator<CreateHistoricImportInput>
{
    public CreateHistoricImportInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.FileName)
            .NotEmpty()
            .WithErrorCode("FILE_REQUIRED")
            .WithMessage("Selecciona un archivo CSV.");
        RuleFor(x => x.Content)
            .NotNull()
            .Must(content => content.Length > 0)
            .WithErrorCode("FILE_EMPTY")
            .WithMessage("El archivo está vacío.");
    }
}
