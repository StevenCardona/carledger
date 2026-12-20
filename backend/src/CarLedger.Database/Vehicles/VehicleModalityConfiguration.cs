using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Vehicles;

internal class VehicleModalityConfiguration : IEntityTypeConfiguration<VehicleModality>
{
    public void Configure(EntityTypeBuilder<VehicleModality> builder)
    {
        builder.ToTable("vehicle_modalities");
        builder.HasOne(modality => modality.Vehicle).WithMany(vehicle => vehicle.Modalities).HasForeignKey(modality => modality.VehicleId);
        builder.ComplexProperty(modality => modality.Details, details => details.ToJson());
    }
}
