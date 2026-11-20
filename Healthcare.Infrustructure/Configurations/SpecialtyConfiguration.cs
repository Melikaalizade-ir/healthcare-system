using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
{
    public void Configure(EntityTypeBuilder<Specialty> builder)
    {
        builder.ToTable("Specialties");

        builder.HasKey(s => s.SpecialtyId);

        builder.Property(s => s.SpecialtyName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(s => s.SpecialtyName)
            .IsUnique();

        builder.Property(s => s.Description)
            .HasMaxLength(500);
    }
}