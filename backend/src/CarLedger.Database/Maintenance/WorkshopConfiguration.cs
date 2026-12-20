using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Maintenance;

internal class WorkshopConfiguration : IEntityTypeConfiguration<Workshop>
{
    public void Configure(EntityTypeBuilder<Workshop> builder)
    {
        builder.ToTable("workshops");
        builder.HasIndex(workshop => new { workshop.UserId, workshop.NormalizedName })
            .IsUnique()
            .HasFilter("deleted_at IS NULL");
        builder.Property(workshop => workshop.Name).HasMaxLength(150);
        builder.Property(workshop => workshop.NormalizedName).HasMaxLength(150);
        builder.Property(workshop => workshop.City).HasMaxLength(100);
        builder.HasOne(workshop => workshop.User).WithMany().HasForeignKey(workshop => workshop.UserId);
    }
}
