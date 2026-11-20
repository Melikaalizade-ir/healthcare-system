using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class PatientSymptomConfiguration
    : IEntityTypeConfiguration<PatientSymptom>
{
    public void Configure(EntityTypeBuilder<PatientSymptom> builder)
    {
        builder.ToTable("PatientSymptoms");

        builder.HasKey(ps => new { ps.PatientId, ps.SymptomId });

        builder.Property(ps => ps.Severity)
            .HasMaxLength(30);

        builder.Property(ps => ps.Notes)
            .HasMaxLength(1000);

        builder.Property(ps => ps.RecordedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(ps => ps.Patient)
            .WithMany(p => p.PatientSymptoms)
            .HasForeignKey(ps => ps.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Symptom)
            .WithMany(s => s.PatientSymptoms)
            .HasForeignKey(ps => ps.SymptomId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}