namespace Healthcare.Domain.Entities;

public class PatientProfile
{
    public int PatientId { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? Gender { get; set; }

    public string? BloodType { get; set; }

    public string? Address { get; set; }

    public User User { get; set; } = null!;

    public MedicalRecord? MedicalRecord { get; set; }

    public ICollection<PatientSymptom> PatientSymptoms { get; set; } = new List<PatientSymptom>();

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
}