using System.Net.Http.Json;
using Healthcare.Application.DTOs;

namespace Healthcare.Blazor.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly TokenProvider _tokenProvider;

    public AuthResponse? CurrentUser { get; private set; }

    public AuthService(
        HttpClient httpClient,
        TokenProvider tokenProvider)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/Auth/login", request);

        if (!response.IsSuccessStatusCode)
            return null;

        CurrentUser = await response.Content.ReadFromJsonAsync<AuthResponse>();

        if (CurrentUser == null)
            return null;

        _tokenProvider.Token = CurrentUser.Token;

        return CurrentUser;
    }

    public void Logout()
    {
        CurrentUser = null;
        _tokenProvider.Token = null;
    }
}