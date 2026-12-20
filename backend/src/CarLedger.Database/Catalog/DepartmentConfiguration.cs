using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("departments");
        builder.HasIndex(department => department.DaneCode).IsUnique();
        builder.Property(department => department.DaneCode).HasMaxLength(10);
        builder.Property(department => department.Name).HasMaxLength(100);
    }
}
