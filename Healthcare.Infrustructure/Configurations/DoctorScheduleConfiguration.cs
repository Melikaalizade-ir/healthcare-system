using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Healthcare.Infrastructure.Configurations;

public class DoctorScheduleConfiguration
    : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.ToTable("DoctorSchedules");

        builder.HasKey(ds => ds.ScheduleId);

        builder.Property(ds => ds.DayOfWeek)
            .IsRequired();

        builder.ToTable("DoctorSchedules", table =>
        {
            table.HasCheckConstraint(
                "CK_DoctorSchedules_DayOfWeek",
                "[DayOfWeek] BETWEEN 0 AND 6");

            table.HasCheckConstraint(
                "CK_DoctorSchedules_TimeRange",
                "[EndTime] > [StartTime]");

            table.HasCheckConstraint(
                "CK_DoctorSchedules_SlotDuration",
                "[SlotDurationMinutes] > 0");
        });

        builder.Property(ds => ds.StartTime)
            .HasColumnType("time");

        builder.Property(ds => ds.EndTime)
            .HasColumnType("time");

        builder.Property(ds => ds.SlotDurationMinutes)
            .IsRequired()
            .HasDefaultValue(30);

        builder.Property(ds => ds.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne(ds => ds.Doctor)
            .WithMany(d => d.DoctorSchedules)
            .HasForeignKey(ds => ds.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}