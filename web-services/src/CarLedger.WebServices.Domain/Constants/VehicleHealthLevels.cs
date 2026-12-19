namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Vehicle health levels (design B-10).</summary>
public static class VehicleHealthLevels
{
    public const string Ok = "ok";
    public const string Attention = "attention";
    public const string High = "high";
    public const string InsufficientHistory = "insufficient_history";
}
