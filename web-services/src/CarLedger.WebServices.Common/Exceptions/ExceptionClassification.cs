namespace CarLedger.WebServices.Common.Exceptions;

/// <summary>Classifies persistence/provider exceptions without taking a hard dependency on EF/Npgsql.</summary>
public static class ExceptionClassification
{
    public static bool IsUniqueViolation(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var message = current.Message;
            if (message.Contains("23505", StringComparison.Ordinal)
                || message.Contains("unique", StringComparison.OrdinalIgnoreCase)
                || message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
