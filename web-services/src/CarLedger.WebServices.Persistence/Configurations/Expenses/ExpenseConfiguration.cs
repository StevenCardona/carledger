using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.WebServices.Persistence.Configurations.Expenses;

public sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses", table =>
            table.HasCheckConstraint(
                "ck_expenses_concept_code",
                "concept_code IS NULL OR concept_code IN "
                + "('oil_change','maintenance_general','soat','tecnomecanica','vehicle_tax','insurance','other')"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ConceptCode).HasMaxLength(30);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.ProviderName).HasMaxLength(200);
        builder.Property(x => x.RatingNote).HasMaxLength(200);
        builder.Property(x => x.PaymentMethod).HasMaxLength(64);
        builder.OwnsRequiredMoney(x => x.Amount, "amount", "currency");

        builder.HasIndex(x => new { x.VehicleId, x.EventDate });
        builder.HasIndex(x => new { x.VehicleId, x.CategoryId, x.EventDate });
        builder.HasIndex(x => new { x.VehicleId, x.ConceptCode });
        builder.HasIndex(x => x.AttachmentId);
        builder.HasIndex(x => x.ProviderId);
        builder.HasIndex(x => x.PolicyId);
        builder.HasIndex(x => x.CreatedByUserId);
        builder.Property(x => x.IsCorrective).HasDefaultValue(false);

        builder.HasOne(x => x.Vehicle)
            .WithMany()
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Provider)
            .WithMany()
            .HasForeignKey(x => x.ProviderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Policy)
            .WithMany()
            .HasForeignKey(x => x.PolicyId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.Attachment)
            .WithMany()
            .HasForeignKey(x => x.AttachmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
