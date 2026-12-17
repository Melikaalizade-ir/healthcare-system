using Healthcare.Application.DTOs;

namespace Healthcare.Application.Interfaces;

public interface IMedicalRecordService
{
    Task<MedicalRecordResponse?> GetMyMedicalRecordAsync(int patientId);

    Task<bool> AddMedicalRecordEntryAsync(
        int patientId,
        CreateMedicalRecordEntryRequest request);
}