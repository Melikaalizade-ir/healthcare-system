using Healthcare.Application.DTOs;

namespace Healthcare.Application.Interfaces;

public interface IPatientProfileService
{
    Task<PatientProfileResponse?> GetMyProfileAsync(int userId);

    Task<bool> UpdateMyProfileAsync(
        int userId,
        UpdatePatientProfileRequest request);
}