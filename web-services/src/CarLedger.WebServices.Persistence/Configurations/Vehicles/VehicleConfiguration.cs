using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Vehicles;

public sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles", table =>
            table.HasCheckConstraint(
                "ck_vehicles_make_model_or_custom",
                "(make_id IS NOT NULL AND model_id IS NOT NULL) "
                + "OR (custom_make IS NOT NULL AND custom_model IS NOT NULL)"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomMake).HasMaxLength(60);
        builder.Property(x => x.CustomModel).HasMaxLength(60);
        builder.Property(x => x.RemovalReason).HasMaxLength(20);
        builder.Property(x => x.Plate).HasMaxLength(16).IsRequired();
        builder.Property(x => x.Vin).HasMaxLength(32);
        builder.Property(x => x.EngineNumber).HasMaxLength(64);
        builder.Property(x => x.ChassisNumber).HasMaxLength(64);
        builder.Property(x => x.Color).HasMaxLength(64);
        builder.Property(x => x.FuelType).HasMaxLength(40);
        builder.Property(x => x.Transmission).HasMaxLength(20);
        builder.Property(x => x.HasGnv).HasDefaultValue(false);
        builder.Property(x => x.Capacity).HasPrecision(10, 2);
        builder.Property(x => x.Status).HasMaxLength(32).IsRequired();
        builder.Property(x => x.VerificationStatus).HasMaxLength(32).IsRequired();
        builder.OwnsMoney(x => x.PurchasePrice, "purchase_price_amount", "purchase_price_currency");

        builder.HasIndex(x => x.Plate)
            .IsUnique()
            .HasFilter("deleted_at IS NULL AND status = 'active'");

        builder.HasIndex(x => x.Status)
            .HasFilter("deleted_at IS NULL");

        builder.HasIndex(x => x.RegistrationCityId);

        builder.HasOne(x => x.Trim)
            .WithMany()
            .HasForeignKey(x => x.TrimId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Make)
            .WithMany()
            .HasForeignKey(x => x.MakeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Model)
            .WithMany()
            .HasForeignKey(x => x.ModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.MakeId);
        builder.HasIndex(x => x.ModelId);

        builder.HasOne(x => x.VehicleClass)
            .WithMany()
            .HasForeignKey(x => x.VehicleClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ServiceType)
            .WithMany()
            .HasForeignKey(x => x.ServiceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RegistrationCity)
            .WithMany()
            .HasForeignKey(x => x.RegistrationCityId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

