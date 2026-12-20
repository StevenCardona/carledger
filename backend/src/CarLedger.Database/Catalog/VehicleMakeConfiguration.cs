using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class VehicleMakeConfiguration : IEntityTypeConfiguration<VehicleMake>
{
    public void Configure(EntityTypeBuilder<VehicleMake> builder)
    {
        builder.ToTable("vehicle_makes");
        builder.HasIndex(make => make.Code).IsUnique();
        builder.Property(make => make.Code).HasMaxLength(50);
        builder.Property(make => make.Name).HasMaxLength(100);
    }
}
