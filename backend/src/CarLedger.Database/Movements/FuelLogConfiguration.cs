using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Movements;

internal class FuelLogConfiguration : IEntityTypeConfiguration<FuelLog>
{
    public void Configure(EntityTypeBuilder<FuelLog> builder)
    {
        builder.ToTable("fuel_logs");
        builder.HasIndex(log => new { log.VehicleId, log.Date });
        builder.Property(log => log.Quantity).HasPrecision(10, 3);
        builder.Property(log => log.Station).HasMaxLength(150);
        builder.HasOne(log => log.Vehicle).WithMany().HasForeignKey(log => log.VehicleId);
        builder.HasOne(log => log.Person).WithMany().HasForeignKey(log => log.PersonId);
    }
}
