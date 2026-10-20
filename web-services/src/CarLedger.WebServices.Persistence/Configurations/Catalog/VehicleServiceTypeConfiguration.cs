using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Catalog;

public sealed class VehicleServiceTypeConfiguration : IEntityTypeConfiguration<VehicleServiceType>
{
    public void Configure(EntityTypeBuilder<VehicleServiceType> builder)
    {
        builder.ToTable("vehicle_service_types");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

