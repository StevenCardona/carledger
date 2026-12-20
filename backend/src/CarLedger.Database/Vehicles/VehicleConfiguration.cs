using CarLedger.Database.Shared.Security;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Vehicles;

internal class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");
        // One active vehicle per plate in an account; sold or inactive vehicles do not block a plate (KB §4.4).
        builder.HasIndex(vehicle => new { vehicle.UserId, vehicle.Plate })
            .IsUnique()
            .HasFilter("status = 'Active' AND deleted_at IS NULL");
        builder.Property(vehicle => vehicle.Plate).HasMaxLength(10);
        builder.Property(vehicle => vehicle.RuntClass).HasMaxLength(100);
        builder.Property(vehicle => vehicle.MakeName).HasMaxLength(100);
        builder.Property(vehicle => vehicle.LineName).HasMaxLength(150);
        builder.Property(vehicle => vehicle.Color).HasMaxLength(50);
        builder.Property(vehicle => vehicle.BodyType).HasMaxLength(100);
        builder.Property(vehicle => vehicle.Vin).HasMaxLength(30);
        builder.Property(vehicle => vehicle.EngineNumber).HasMaxLength(50);
        builder.Property(vehicle => vehicle.ChassisNumber).HasMaxLength(50);
        builder.Property(vehicle => vehicle.SerialNumber).HasMaxLength(50);
        builder.Property(vehicle => vehicle.TransitLicenceNumber).HasMaxLength(50);
        builder.Property(vehicle => vehicle.TransitAuthority).HasMaxLength(150);
        builder.Property(vehicle => vehicle.OwnerName).IsEncrypted();
        builder.Property(vehicle => vehicle.OwnerDocumentNumber).IsEncrypted();
        builder.HasOne(vehicle => vehicle.User).WithMany().HasForeignKey(vehicle => vehicle.UserId);
        builder.HasOne(vehicle => vehicle.RegistrationMunicipality).WithMany().HasForeignKey(vehicle => vehicle.RegistrationMunicipalityId);
        builder.HasOne(vehicle => vehicle.Make).WithMany().HasForeignKey(vehicle => vehicle.MakeId);
        builder.HasOne(vehicle => vehicle.Model).WithMany().HasForeignKey(vehicle => vehicle.ModelId);
    }
}
