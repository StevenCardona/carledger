using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
{
    public void Configure(EntityTypeBuilder<VehicleModel> builder)
    {
        builder.ToTable("vehicle_models");
        builder.HasIndex(model => new { model.MakeId, model.Code }).IsUnique();
        builder.Property(model => model.Code).HasMaxLength(80);
        builder.Property(model => model.Name).HasMaxLength(150);
        builder.HasOne(model => model.Make).WithMany(make => make.Models).HasForeignKey(model => model.MakeId);
    }
}
