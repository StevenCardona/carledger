using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Operations;

public sealed class HistoricImportConfiguration : IEntityTypeConfiguration<HistoricImport>
{
    public void Configure(EntityTypeBuilder<HistoricImport> builder)
    {
        builder.ToTable("imports", table =>
            table.HasCheckConstraint(
                "ck_imports_status",
                "status IN ('preview','confirmed','failed')"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.VehicleId, x.CreatedAt });

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Rows)
            .WithOne(x => x.Import)
            .HasForeignKey(x => x.ImportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
