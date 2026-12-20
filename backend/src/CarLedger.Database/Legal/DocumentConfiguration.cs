using CarLedger.Database.Shared.Security;
using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Legal;

internal class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents");
        // One current document of each type per owner; older ones stay as history.
        builder.HasIndex(document => new { document.OwnerType, document.OwnerId, document.Type })
            .IsUnique()
            .HasFilter("is_current AND deleted_at IS NULL");
        builder.Property(document => document.FrontFileKey).HasMaxLength(200);
        builder.Property(document => document.BackFileKey).HasMaxLength(200);
        builder.Property(document => document.ReadFieldsJson).IsEncrypted();
        builder.Property(document => document.DifferencesJson).IsEncrypted();
        builder.HasOne(document => document.User).WithMany().HasForeignKey(document => document.UserId);
    }
}
