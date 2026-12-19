using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Providers;

public sealed class ProviderConfiguration : IEntityTypeConfiguration<Provider>
{
    public void Configure(EntityTypeBuilder<Provider> builder)
    {
        builder.ToTable("providers", table =>
        {
            table.HasCheckConstraint(
                "ck_providers_type",
                "type IN ('workshop','fuel_station','car_wash','tow','insurer','tramitador','parts_store','other')");
            table.HasCheckConstraint(
                "ck_providers_status",
                "status IN ('active','merged')");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();

        builder.HasIndex(x => new { x.Type, x.NormalizedName, x.CityId })
            .IsUnique()
            .HasFilter("deleted_at IS NULL AND status = 'active'");
        builder.HasIndex(x => x.CreatedByUserId);
        builder.HasIndex(x => x.CityId);

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.MergedInto)
            .WithMany()
            .HasForeignKey(x => x.MergedIntoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
