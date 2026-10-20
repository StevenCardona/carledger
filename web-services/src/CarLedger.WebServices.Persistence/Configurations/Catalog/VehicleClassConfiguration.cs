using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Catalog;

public sealed class VehicleClassConfiguration : IEntityTypeConfiguration<VehicleClass>
{
    public void Configure(EntityTypeBuilder<VehicleClass> builder)
    {
        builder.ToTable("vehicle_classes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Group).HasMaxLength(40).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

