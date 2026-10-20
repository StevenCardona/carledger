using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Vehicles;

public sealed class VehicleFieldChangeConfiguration : IEntityTypeConfiguration<VehicleFieldChange>
{
    public void Configure(EntityTypeBuilder<VehicleFieldChange> builder)
    {
        builder.ToTable("vehicle_field_changes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FieldName).HasMaxLength(64).IsRequired();
        builder.Property(x => x.OldValue).HasMaxLength(2000);
        builder.Property(x => x.NewValue).HasMaxLength(2000);
        builder.HasIndex(x => new { x.VehicleId, x.ChangedAt });
        builder.HasIndex(x => new { x.UserId, x.ChangedAt });

        builder.HasOne<Vehicle>()
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

