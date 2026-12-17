using Healthcare.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GeminiTestController : ControllerBase
{
    private readonly GeminiService _geminiService;

    public GeminiTestController(GeminiService geminiService)
    {
        _geminiService = geminiService;
    }

    [HttpPost("test")]
    public async Task<IActionResult> TestGemini([FromBody] GeminiTestRequest request)
    {
        var response = await _geminiService.SendMessageAsync(request.Message);
        return Ok(new { response });
    }
}

public class GeminiTestRequest
{
    public string Message { get; set; } = string.Empty;
}