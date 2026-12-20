using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Legal;

internal class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments");
        builder.HasIndex(attachment => new { attachment.OwnerType, attachment.OwnerId });
        builder.Property(attachment => attachment.FileKey).HasMaxLength(200);
        builder.Property(attachment => attachment.ContentType).HasMaxLength(100);
        builder.HasOne(attachment => attachment.User).WithMany().HasForeignKey(attachment => attachment.UserId);
    }
}
