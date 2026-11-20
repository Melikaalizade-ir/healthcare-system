using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class DoctorProfileConfiguration
    : IEntityTypeConfiguration<DoctorProfile>
{
    public void Configure(EntityTypeBuilder<DoctorProfile> builder)
    {
        builder.ToTable("DoctorProfiles");

        builder.HasKey(d => d.DoctorId);

        builder.Property(d => d.MedicalLicenseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(d => d.MedicalLicenseNumber)
            .IsUnique();

        builder.Property(d => d.Biography)
            .HasMaxLength(2000);

        builder.Property(d => d.ConsultationFee)
            .HasPrecision(18, 2);

        builder.Property(d => d.IsVerified)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(d => d.User)
            .WithOne(u => u.DoctorProfile)
            .HasForeignKey<DoctorProfile>(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}