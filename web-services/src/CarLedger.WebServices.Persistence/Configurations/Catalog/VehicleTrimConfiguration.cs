using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Catalog;

public sealed class VehicleTrimConfiguration : IEntityTypeConfiguration<VehicleTrim>
{
    public void Configure(EntityTypeBuilder<VehicleTrim> builder)
    {
        builder.ToTable("vehicle_trims");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Engine).HasMaxLength(120);
        builder.Property(x => x.FuelType).HasMaxLength(40);
        builder.Property(x => x.Transmission).HasMaxLength(40);
        builder.Property(x => x.OfficialConsumptionKmPerGallon).HasPrecision(10, 3);
        builder.HasIndex(x => new { x.ModelId, x.Code }).IsUnique();
        builder.HasOne(x => x.Model)
            .WithMany(x => x.Trims)
            .HasForeignKey(x => x.ModelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

