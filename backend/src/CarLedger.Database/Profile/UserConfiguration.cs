using CarLedger.Database.Shared.Security;
using CarLedger.Models.Profile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Profile;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasIndex(user => user.ClerkUserId).IsUnique();
        builder.Property(user => user.ClerkUserId).HasMaxLength(100);
        builder.Property(user => user.FullName).HasMaxLength(200);
        builder.Property(user => user.Email).HasMaxLength(320);
        builder.Property(user => user.ConsentVersion).HasMaxLength(50);
        builder.Property(user => user.IdentityDocumentNumber).IsEncrypted();
    }
}
