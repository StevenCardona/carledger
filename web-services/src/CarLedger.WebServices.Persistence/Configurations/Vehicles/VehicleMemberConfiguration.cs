using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Vehicles;

public sealed class VehicleMemberConfiguration : IEntityTypeConfiguration<VehicleMember>
{
    public void Configure(EntityTypeBuilder<VehicleMember> builder)
    {
        builder.ToTable("vehicle_members", table =>
        {
            table.HasCheckConstraint(
                "ck_vehicle_members_role",
                "role IN ('owner','admin','collaborator','viewer')");
            table.HasCheckConstraint(
                "ck_vehicle_members_status",
                "status IN ('pending','active','revoked')");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Role).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.InviteTokenHash).HasMaxLength(128);

        builder.HasIndex(x => new { x.VehicleId, x.UserId })
            .IsUnique()
            .HasFilter("user_id IS NOT NULL AND status = 'active' AND deleted_at IS NULL");
        builder.HasIndex(x => x.InviteTokenHash)
            .IsUnique()
            .HasFilter("invite_token_hash IS NOT NULL AND deleted_at IS NULL");
        builder.HasIndex(x => new { x.VehicleId, x.Status });
        builder.HasIndex(x => x.UserId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InvitedByUser)
            .WithMany()
            .HasForeignKey(x => x.InvitedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
