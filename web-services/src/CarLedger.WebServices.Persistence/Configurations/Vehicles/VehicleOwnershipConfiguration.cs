using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Vehicles;

public sealed class VehicleOwnershipConfiguration : IEntityTypeConfiguration<VehicleOwnership>
{
    public void Configure(EntityTypeBuilder<VehicleOwnership> builder)
    {
        builder.ToTable("vehicle_ownerships");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.VehicleId)
            .IsUnique()
            .HasFilter("ended_on IS NULL AND deleted_at IS NULL");

        builder.HasIndex(x => new { x.UserId, x.EndedOn });
        builder.HasIndex(x => new { x.VehicleId, x.StartedOn });

        builder.HasOne(x => x.Vehicle)
            .WithMany(x => x.Ownerships)
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

