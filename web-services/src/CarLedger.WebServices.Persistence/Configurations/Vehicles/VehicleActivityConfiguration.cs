using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Vehicles;

public sealed class VehicleActivityConfiguration : IEntityTypeConfiguration<VehicleActivity>
{
    public void Configure(EntityTypeBuilder<VehicleActivity> builder)
    {
        builder.ToTable("vehicle_activities");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ActivityType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.PlatformOrClient).HasMaxLength(160);

        builder.HasIndex(x => x.VehicleId)
            .IsUnique()
            .HasFilter("ended_on IS NULL AND deleted_at IS NULL");

        builder.HasIndex(x => new { x.VehicleId, x.StartedOn });

        builder.HasOne(x => x.Vehicle)
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

