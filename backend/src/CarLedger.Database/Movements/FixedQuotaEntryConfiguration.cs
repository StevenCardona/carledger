using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarLedger.Database.Movements;

internal class FixedQuotaEntryConfiguration : IEntityTypeConfiguration<FixedQuotaEntry>
{
    public void Configure(EntityTypeBuilder<FixedQuotaEntry> builder)
    {
        builder.ToTable("fixed_quota_entries");
        builder.HasIndex(entry => new { entry.FixedQuotaId, entry.Date });
        builder.Property(entry => entry.Note).HasMaxLength(500);
        builder.HasOne(entry => entry.FixedQuota).WithMany().HasForeignKey(entry => entry.FixedQuotaId);
    }
}
