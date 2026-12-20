namespace CarLedger.Application.Shared.Results;

/// <summary>
/// Kind of expected failure; the API maps each one to an HTTP status.
/// </summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Busy
}
