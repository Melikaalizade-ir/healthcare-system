using Healthcare.Application.Interfaces;
using Healthcare.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;


namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Patient")]
public class ChatbotController : ControllerBase
{
    private readonly ChatbotService _chatbotService;

    public ChatbotController(ChatbotService chatbotService)
    {
        _chatbotService = chatbotService;
    }

    [HttpPost("message")]
    public async Task<IActionResult> SendMessage(
        [FromBody] ChatbotMessageRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message cannot be empty.");
        if (request.Message.Length > 4000)
        {
            return BadRequest(new
            {
                Message = "Message cannot exceed 4000 characters."
            });
        }
        try
        {
            var response = await _chatbotService.GetResponseAsync(userId, request.Message);
           
            return Ok(new
            {
                UserId = userId,
                Message = request.Message,
                Response = response
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                Message = "AI service is temporarily unavailable. Please try again later."
            });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(503, new
            {
                Message = "AI service returned an invalid response. Please try again."
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                Message = "An unexpected error occurred while processing your message."
            });
        }

    }
    [HttpGet("my-sessions")]
    public async Task<IActionResult> GetMySessions()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var patientId))
            return Unauthorized();

        var sessions = await _chatbotService.GetPatientSessionsAsync(patientId);

        return Ok(sessions);
    }
    [HttpGet("sessions/{sessionId}/messages")]
    public async Task<IActionResult> GetSessionMessages(int sessionId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var patientId))
            return Unauthorized();

        var messages = await _chatbotService.GetSessionMessagesAsync(
            patientId,
            sessionId);

        return Ok(messages);
    }
    [HttpPut("sessions/{sessionId}/end")]
    public async Task<IActionResult> EndSession(int sessionId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var patientId))
            return Unauthorized();

        var result = await _chatbotService.EndSessionAsync(
            patientId,
            sessionId);

        if (!result)
            return NotFound("Active chat session not found.");

        return Ok("Chat session ended successfully.");
    }
}

public class ChatbotMessageRequest
{
    [Required(ErrorMessage = "Message is required.")]
    [MinLength(2, ErrorMessage = "Message must contain at least 2 characters.")]
    [MaxLength(4000, ErrorMessage = "Message cannot exceed 4000 characters.")]
    public string Message { get; set; } = string.Empty;
}