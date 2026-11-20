namespace Healthcare.Domain.Entities;

public class PatientSymptom
{
    public int PatientId { get; set; }

    public int SymptomId { get; set; }

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public string? Severity { get; set; }

    public string? Notes { get; set; }

    public PatientProfile Patient { get; set; } = null!;

    public Symptom Symptom { get; set; } = null!;
}