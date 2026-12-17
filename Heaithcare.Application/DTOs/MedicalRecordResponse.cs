namespace Healthcare.Application.DTOs;

public class MedicalRecordResponse
{
    public int MedicalRecordId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdatedAt { get; set; }

    public List<MedicalRecordEntryResponse> Entries { get; set; }
        = new List<MedicalRecordEntryResponse>();
}