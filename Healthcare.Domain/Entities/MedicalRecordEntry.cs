namespace Healthcare.Domain.Entities;

public class MedicalRecordEntry
{
    public int EntryId { get; set; }

    public int MedicalRecordId { get; set; }

    public string EntryType { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public MedicalRecord MedicalRecord { get; set; } = null!;
}