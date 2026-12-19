using CarLedger.WebServices.Common.Results;
using FluentValidation.Results;

namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>Maps FluentValidation failures to API messages.</summary>
internal static class ValidationMessages
{
    public static IEnumerable<Message> From(ValidationResult validation) =>
        validation.Errors.Select(error => new Message(
            string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
            error.ErrorMessage));
}
