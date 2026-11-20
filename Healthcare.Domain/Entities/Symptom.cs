namespace Healthcare.Domain.Entities;

public class Symptom
{
    public int SymptomId { get; set; }

    public string SymptomName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<PatientSymptom> PatientSymptoms { get; set; } = new List<PatientSymptom>();
}