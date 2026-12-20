using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Shared.Security;

/// <summary>
/// Marks a string column as encrypted. <see cref="AppDbContext"/> attaches the value converter to every marked
/// property, so each configuration only says which columns are sensitive.
/// </summary>
public static class EncryptedPropertyExtensions
{
    public const string AnnotationName = "CarLedger:Encrypted";

    public static PropertyBuilder<TProperty> IsEncrypted<TProperty>(this PropertyBuilder<TProperty> builder)
    {
        builder.HasAnnotation(AnnotationName, true);

        return builder;
    }
}
