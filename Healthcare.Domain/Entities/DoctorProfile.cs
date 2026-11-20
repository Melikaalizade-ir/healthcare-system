namespace Healthcare.Domain.Entities;

public class DoctorProfile
{
    public int DoctorId { get; set; }

    public string MedicalLicenseNumber { get; set; } = string.Empty;

    public string? Biography { get; set; }

    public decimal ConsultationFee { get; set; }

    public bool IsVerified { get; set; } = false;

    public User User { get; set; } = null!;

    public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new List<DoctorSpecialty>();

    public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}