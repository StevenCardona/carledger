namespace CarLedger.WebServices.Common.Results;

public enum ResultStatus
{
    Success = 0,
    ValidationError = 1,
    Unauthorized = 2,
    Forbidden = 3,
    NotFound = 4,
    Conflict = 5,
    TooManyRequests = 6,
    Error = 7,
    UnprocessableEntity = 8
}
