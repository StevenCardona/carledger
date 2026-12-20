using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CarLedger.Database.Shared.Security;

/// <summary>
/// Value converter that encrypts a string when it is written and decrypts it when it is read.
/// </summary>
public class EncryptedStringConverter(DataProtector protector) : ValueConverter<string, string>(
    plainText => protector.Protect(plainText),
    stored => protector.Unprotect(stored));
