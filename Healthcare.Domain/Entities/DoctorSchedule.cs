namespace Healthcare.Domain.Entities;

public class DoctorSchedule
{
    public int ScheduleId { get; set; }

    public int DoctorId { get; set; }

    public int DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int SlotDurationMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;

    public DoctorProfile Doctor { get; set; } = null!;
}