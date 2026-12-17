namespace Healthcare.Application.DTOs;

public class MedicalRecordEntryResponse
{
    public int EntryId { get; set; }
    public string EntryType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
}