using CarLedger.Database.Shared.Security;
using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.People;

internal class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("people");
        // The document number is encrypted, so uniqueness is checked on its blind index (keyed hash).
        builder.HasIndex(person => new { person.UserId, person.DocumentType, person.DocumentNumberHash })
            .IsUnique()
            .HasFilter("document_number_hash IS NOT NULL AND deleted_at IS NULL");
        builder.HasIndex(person => person.UserId)
            .IsUnique()
            .HasFilter("is_generic_client AND deleted_at IS NULL")
            .HasDatabaseName("ix_people_user_id_generic_client");
        builder.Property(person => person.FullName).HasMaxLength(200);
        builder.Property(person => person.DocumentNumberHash).HasMaxLength(64);
        builder.Property(person => person.Phone).HasMaxLength(30);
        builder.Property(person => person.DocumentNumber).IsEncrypted();
        builder.Property(person => person.LicenceNumber).IsEncrypted();
        builder.ComplexCollection(person => person.LicenceCategories, categories => categories.ToJson());
        builder.HasOne(person => person.User).WithMany().HasForeignKey(person => person.UserId);
    }
}
