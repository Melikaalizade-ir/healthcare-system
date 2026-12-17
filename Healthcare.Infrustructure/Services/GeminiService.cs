using Azure;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace Healthcare.Infrastructure.Services;

public class GeminiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiService(
    HttpClient httpClient,
    IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> SendMessageAsync(string message)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        var model = _configuration["Gemini:Model"];

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

        var requestBody = new
        {
            contents = new[]
        {
new
{
parts = new[]
{
new { text = message }
}
}
}
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("x-goog-api-key", apiKey);
        request.Content = JsonContent.Create(requestBody);

        var response = await _httpClient.SendAsync(request);
        var responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                "Gemini service is temporarily unavailable.",
                null,
                response.StatusCode);
        }

        using var document = JsonDocument.Parse(responseText);

        if (!document.RootElement.TryGetProperty("candidates", out var candidates)
      || candidates.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "AI service returned an empty response.");
        }

        var content = candidates[0].GetProperty("content");

        if (!content.TryGetProperty("parts", out var parts)
            || parts.GetArrayLength() == 0)
        {
            throw new InvalidOperationException(
                "AI service returned an invalid response.");
        }

        var text = parts[0].TryGetProperty("text", out var textElement)
            ? textElement.GetString()
            : null;

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException(
                "AI service returned an empty response.");
        }

        return text;
    }
}
