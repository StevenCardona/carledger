using CarLedger.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Catalog;

internal class ExpenseConceptConfiguration : IEntityTypeConfiguration<ExpenseConcept>
{
    public void Configure(EntityTypeBuilder<ExpenseConcept> builder)
    {
        builder.ToTable("expense_concepts");
        builder.HasIndex(concept => concept.Code).IsUnique();
        builder.Property(concept => concept.Code).HasMaxLength(50);
        builder.Property(concept => concept.Name).HasMaxLength(100);
        builder.HasOne(concept => concept.Category).WithMany(category => category.Concepts).HasForeignKey(concept => concept.CategoryId);
    }
}
