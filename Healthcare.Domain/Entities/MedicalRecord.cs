namespace Healthcare.Domain.Entities;

public class MedicalRecord
{
    public int MedicalRecordId { get; set; }

    public int PatientId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    public PatientProfile Patient { get; set; } = null!;

    public ICollection<MedicalRecordEntry> Entries { get; set; } = new List<MedicalRecordEntry>();
}