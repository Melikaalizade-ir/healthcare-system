using System.Net.Http.Json; using System.Net.Http.Headers; using Healthcare.Application.DTOs;
namespace Healthcare.Blazor.Services;
public class ChatbotApiService {
    private readonly HttpClient _httpClient;
    private readonly TokenProvider _tokenProvider;
    public ChatbotApiService(
        HttpClient httpClient,
        TokenProvider tokenProvider)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url)
    {
        if (string.IsNullOrEmpty(_tokenProvider.Token))
            throw new InvalidOperationException("ابتدا باید وارد حساب کاربری شوید.");

        var request = new HttpRequestMessage(method, url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _tokenProvider.Token);

        return request;
    }

    public async Task<string?> SendMessageAsync(string message)
    {
        using var request = CreateRequest(
            HttpMethod.Post, "api/Chatbot/message");

        request.Content = JsonContent.Create(new { Message = message });

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ChatbotResponse>();

        return result?.Response;
    }

    public async Task<List<ChatSessionResponse>?> GetMySessionsAsync()
    {
        using var request = CreateRequest(
            HttpMethod.Get, "api/Chatbot/my-sessions");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<ChatSessionResponse>>();
    }

    public async Task<List<ChatMessageResponse>?> GetSessionMessagesAsync(int sessionId)
    {
        using var request = CreateRequest(
            HttpMethod.Get, $"api/Chatbot/sessions/{sessionId}/messages");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<ChatMessageResponse>>();
    }

    public async Task EndSessionAsync(int sessionId)
    {
        using var request = CreateRequest(
            HttpMethod.Put, $"api/Chatbot/sessions/{sessionId}/end");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    private class ChatbotResponse
    {
        public string? Response { get; set; }
    }
}
