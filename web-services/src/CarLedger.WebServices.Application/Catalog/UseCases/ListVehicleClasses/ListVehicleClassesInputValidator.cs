using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListVehicleClasses;

public sealed class ListVehicleClassesInputValidator : AbstractValidator<ListVehicleClassesInput>
{
    public ListVehicleClassesInputValidator()
    {
    }
}
