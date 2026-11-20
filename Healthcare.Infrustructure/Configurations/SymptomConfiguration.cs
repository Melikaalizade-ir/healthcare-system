using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class SymptomConfiguration : IEntityTypeConfiguration<Symptom>
{
    public void Configure(EntityTypeBuilder<Symptom> builder)
    {
        builder.ToTable("Symptoms");

        builder.HasKey(s => s.SymptomId);

        builder.Property(s => s.SymptomName)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(s => s.SymptomName)
            .IsUnique();

        builder.Property(s => s.Description)
            .HasMaxLength(500);
    }
}