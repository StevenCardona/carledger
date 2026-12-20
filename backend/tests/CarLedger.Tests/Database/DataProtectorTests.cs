using System.Security.Cryptography;
using CarLedger.Database.Shared.Security;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Database;

public class DataProtectorTests
{
    private readonly DataProtector protector = TestKeys.CreateProtector();

    [Fact]
    public void Unprotect_ReturnsTheOriginalText()
    {
        string stored = protector.Protect("1.234.567.890");

        string plainText = protector.Unprotect(stored);

        Assert.Equal("1.234.567.890", plainText);
    }

    [Fact]
    public void Protect_DoesNotStoreThePlainText_AndDiffersEachTime()
    {
        string first = protector.Protect("1234567890");
        string second = protector.Protect("1234567890");

        Assert.DoesNotContain("1234567890", first);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Unprotect_RejectsATamperedValue()
    {
        string stored = protector.Protect("1234567890");
        byte[] payload = Convert.FromBase64String(stored);
        payload[^1] ^= 1;
        string tampered = Convert.ToBase64String(payload);

        Assert.ThrowsAny<CryptographicException>(() => protector.Unprotect(tampered));
    }

    [Fact]
    public void Unprotect_RejectsAValueProtectedWithAnotherKey()
    {
        DataProtector otherProtector = new(Convert.ToBase64String(new byte[32]));
        string stored = otherProtector.Protect("1234567890");

        Assert.ThrowsAny<CryptographicException>(() => protector.Unprotect(stored));
    }

    [Fact]
    public void ComputeBlindIndex_IsStable_AndIgnoresCaseAndSpaces()
    {
        string first = protector.ComputeBlindIndex("AB 123");
        string second = protector.ComputeBlindIndex("  ab 123 ");
        string other = protector.ComputeBlindIndex("AB 124");

        Assert.Equal(first, second);
        Assert.NotEqual(first, other);
        Assert.DoesNotContain("123", first);
    }

    [Theory]
    [InlineData("not base64 !!")]
    [InlineData("AAAA")]
    public void Constructor_RejectsAnInvalidKey(string key)
    {
        Assert.Throws<InvalidOperationException>(() => new DataProtector(key));
    }
}
