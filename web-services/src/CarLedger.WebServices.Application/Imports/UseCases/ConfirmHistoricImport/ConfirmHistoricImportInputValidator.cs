using FluentValidation;

namespace CarLedger.WebServices.Application.Imports.UseCases.ConfirmHistoricImport;

public sealed class ConfirmHistoricImportInputValidator : AbstractValidator<ConfirmHistoricImportInput>
{
    public ConfirmHistoricImportInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.ImportId).NotEmpty();
    }
}
