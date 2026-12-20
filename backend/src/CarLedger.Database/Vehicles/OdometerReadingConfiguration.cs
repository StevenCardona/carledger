using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Vehicles;

internal class OdometerReadingConfiguration : IEntityTypeConfiguration<OdometerReading>
{
    public void Configure(EntityTypeBuilder<OdometerReading> builder)
    {
        builder.ToTable("odometer_readings");
        builder.HasIndex(reading => new { reading.VehicleId, reading.ReadingDate });
        builder.Property(reading => reading.Reason).HasMaxLength(300);
        builder.HasOne(reading => reading.Vehicle).WithMany().HasForeignKey(reading => reading.VehicleId);
    }
}
