using CarLedger.Application.Shared.Results;

namespace CarLedger.Application.Legal;

public static class LegalErrors
{
    public static Error NotApplicable()
    {
        Error error = Error.NotFound("obligation.not_applicable", "Ese documento no aplica para este vehículo.");

        return error;
    }

    public static Error NotPayable()
    {
        Error error = Error.Validation("obligation.not_payable", "Ese documento no se paga: solo tiene una fecha.");

        return error;
    }
}
