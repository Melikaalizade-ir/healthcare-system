using System.Net.Http.Json;
using Healthcare.Application.DTOs;

namespace Healthcare.Blazor.Services;

public class PatientApiService
{
    private readonly HttpClient _httpClient;

    public PatientApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PatientProfileResponse?> GetMyProfileAsync()
    {
        return await _httpClient.GetFromJsonAsync<PatientProfileResponse>(
            "api/Patients/my-profile");
    }
}