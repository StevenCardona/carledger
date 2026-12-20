using CarLedger.Database.Shared.Security;

namespace CarLedger.Tests.Shared;

/// <summary>
/// A fixed key for tests only; the real one lives in <c>.env</c>.
/// </summary>
public static class TestKeys
{
    public static DataProtector CreateProtector()
    {
        byte[] keyBytes = new byte[32];
        Array.Fill(keyBytes, (byte)7);

        string base64Key = Convert.ToBase64String(keyBytes);
        DataProtector protector = new(base64Key);

        return protector;
    }
}
