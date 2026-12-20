using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Vehicles;

internal class VehiclePhotoConfiguration : IEntityTypeConfiguration<VehiclePhoto>
{
    public void Configure(EntityTypeBuilder<VehiclePhoto> builder)
    {
        builder.ToTable("vehicle_photos");
        builder.Property(photo => photo.FileKey).HasMaxLength(200);
        builder.Property(photo => photo.ContentType).HasMaxLength(100);
        builder.HasOne(photo => photo.Vehicle).WithMany(vehicle => vehicle.Photos).HasForeignKey(photo => photo.VehicleId);
    }
}
