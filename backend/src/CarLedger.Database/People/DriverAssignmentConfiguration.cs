using CarLedger.Models.People;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.People;

internal class DriverAssignmentConfiguration : IEntityTypeConfiguration<DriverAssignment>
{
    public void Configure(EntityTypeBuilder<DriverAssignment> builder)
    {
        builder.ToTable("driver_assignments");
        builder.HasIndex(assignment => new { assignment.VehicleId, assignment.ValidFrom });
        builder.HasOne(assignment => assignment.Vehicle).WithMany().HasForeignKey(assignment => assignment.VehicleId);
        builder.HasOne(assignment => assignment.Person).WithMany().HasForeignKey(assignment => assignment.PersonId);
    }
}
