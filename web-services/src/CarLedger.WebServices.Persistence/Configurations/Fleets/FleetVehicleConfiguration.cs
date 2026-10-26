using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Fleets;

public sealed class FleetVehicleConfiguration : IEntityTypeConfiguration<FleetVehicle>
{
    public void Configure(EntityTypeBuilder<FleetVehicle> builder)
    {
        builder.ToTable("fleet_vehicles");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.FleetId, x.VehicleId })
            .IsUnique()
            .HasFilter("deleted_at IS NULL");
        builder.HasIndex(x => x.VehicleId);

        builder.HasOne(x => x.Fleet)
            .WithMany(x => x.Vehicles)
            .HasForeignKey(x => x.FleetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
