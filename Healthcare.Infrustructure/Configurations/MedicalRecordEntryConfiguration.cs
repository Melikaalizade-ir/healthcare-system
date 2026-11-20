using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class MedicalRecordEntryConfiguration
    : IEntityTypeConfiguration<MedicalRecordEntry>
{
    public void Configure(EntityTypeBuilder<MedicalRecordEntry> builder)
    {
        builder.ToTable("MedicalRecordEntries");

        builder.HasKey(e => e.EntryId);

        builder.Property(e => e.EntryType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(e => e.RecordedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(e => e.MedicalRecord)
            .WithMany(m => m.Entries)
            .HasForeignKey(e => e.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}