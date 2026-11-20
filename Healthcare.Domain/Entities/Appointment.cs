namespace Healthcare.Domain.Entities;

public class Appointment
{
    public int AppointmentId { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public int DurationMinutes { get; set; } = 30;

    public string Status { get; set; } = "Pending";

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public PatientProfile Patient { get; set; } = null!;

    public DoctorProfile Doctor { get; set; } = null!;
}