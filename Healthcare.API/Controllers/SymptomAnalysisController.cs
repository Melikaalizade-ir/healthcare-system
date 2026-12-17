using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Healthcare.Infrastructure;
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Patient")]
public class SymptomAnalysisController : ControllerBase
{
    private readonly ISymptomAnalysisService _analysisService;
    private readonly ISymptomConversationService _conversationService;
    private readonly ApplicationDbContext _context;
    public SymptomAnalysisController(
        ISymptomAnalysisService analysisService,
        ISymptomConversationService conversationService,
        ApplicationDbContext context)
    {
        _analysisService = analysisService;
        _conversationService = conversationService;
        _context = context;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> Analyze(
    [FromBody] SymptomAnalysisRequest request)
    {
        var patientIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(patientIdClaim, out var patientId))
            return Unauthorized();

        if (string.IsNullOrWhiteSpace(request.Symptoms))
            return BadRequest("Symptoms cannot be empty.");

        var patient = await _context.PatientProfiles
            .FirstOrDefaultAsync(p => p.PatientId == patientId);

        if (patient == null)
            return NotFound("Patient profile not found.");

        var analysis = await _analysisService.AnalyzeSymptomsAsync(request);

        var session = new ChatSession
        {
            PatientId = patientId,
            Status = analysis.AgentDecision == "Complete" ||
              analysis.AgentDecision == "Escalate"
         ? "Completed"
         : "Active"
        };

        _context.ChatSessions.Add(session);

        await _context.SaveChangesAsync();

        var patientMessage = new ChatMessage
        {
            ChatSessionId = session.ChatSessionId,
            SenderType = "Patient",
            MessageType = "Answer",
            MessageText = request.Symptoms
        };

        var assistantMessage = new ChatMessage
        {
            ChatSessionId = session.ChatSessionId,
            SenderType = "Assistant",
            MessageType = analysis.MissingInformation.Any()
         ? "Question"
         : "Summary",
            MessageText = analysis.MissingInformation.FirstOrDefault()
         ?? analysis.InitialAssessment
        };

        _context.ChatMessages.AddRange(patientMessage, assistantMessage);

        if (analysis.AgentDecision == "Complete" ||
     analysis.AgentDecision == "Escalate")
        {
            session.Summary = analysis.DoctorSummary;
        }

        await _context.SaveChangesAsync();

        analysis.ChatSessionId = session.ChatSessionId;

        return Ok(analysis);
    }

    [HttpPost("follow-up")]
    public async Task<IActionResult> FollowUp(
     [FromBody] SymptomFollowUpRequest request)
    {
        var patientIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(patientIdClaim, out var patientId))
            return Unauthorized();

        var result = await _conversationService.ProcessAnswerAsync(
            patientId,
            request);

        return Ok(result);
    }
}