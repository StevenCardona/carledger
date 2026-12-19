using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Expenses;

public sealed class FuelLogConfiguration : IEntityTypeConfiguration<FuelLog>
{
    public void Configure(EntityTypeBuilder<FuelLog> builder)
    {
        builder.ToTable("fuel_logs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Gallons).HasPrecision(12, 3);
        builder.Property(x => x.FuelType).HasMaxLength(40).IsRequired();
        builder.OwnsRequiredMoney(x => x.PricePerGallon, "price_per_gallon_amount", "price_per_gallon_currency");
        builder.HasIndex(x => x.ExpenseId).IsUnique();
        builder.HasIndex(x => new { x.VehicleId, x.EventDate });
        builder.HasIndex(x => new { x.VehicleId, x.IsFullTank, x.EventDate });
        builder.HasIndex(x => x.StationProviderId);
        builder.HasIndex(x => x.CreatedByUserId);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Expense)
            .WithOne(x => x.FuelLog)
            .HasForeignKey<FuelLog>(x => x.ExpenseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StationProvider)
            .WithMany()
            .HasForeignKey(x => x.StationProviderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

