using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Services;

public class SymptomConversationService : ISymptomConversationService
{
    private readonly ISymptomAnalysisService _analysisService;
    private readonly ApplicationDbContext _context;

    public SymptomConversationService(
        ISymptomAnalysisService analysisService,
        ApplicationDbContext context)
    {
        _analysisService = analysisService;
        _context = context;
    }

    public async Task<SymptomConversationResponse> ProcessAnswerAsync(
        int patientId,
        SymptomFollowUpRequest request)
    {
        var session = await _context.ChatSessions
            .Include(s => s.Messages)
            .Include(s=>s.Patient)
            .FirstOrDefaultAsync(s =>
                s.ChatSessionId == request.ChatSessionId &&
                s.PatientId == patientId &&
                s.Status == "Active");

        if (session == null)
            throw new InvalidOperationException("Active chat session not found.");

        if (string.IsNullOrWhiteSpace(request.PatientAnswer))
            throw new ArgumentException("Patient answer cannot be empty.");
        if (session.Messages.Any(m =>
    m.SenderType == "Patient" &&
    m.MessageText == request.PatientAnswer))
        {
            throw new InvalidOperationException(
                "This answer has already been submitted.");
        }

        var previousAnswers = session.Messages
            .Where(m => m.SenderType == "Patient")
            .OrderBy(m => m.SentAt)
            .Select(m => m.MessageText);

        var allSymptoms = string.Join(
            "\n",
            previousAnswers.Append(request.PatientAnswer));

        var birthDate = session.Patient.BirthDate;
        int? age = null;

        if (birthDate.HasValue)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var calculatedAge = today.Year - birthDate.Value.Year;

            if (birthDate.Value > today.AddYears(-calculatedAge))
                calculatedAge--;

            age = calculatedAge;
        }
        var previousQuestions = session.Messages
    .Where(m => m.MessageType == "Question")
    .Where(m => !string.IsNullOrWhiteSpace(m.MessageText))
    .Select(m => m.MessageText)
    .ToList();

        var analysisRequest = new SymptomAnalysisRequest
        {
            Symptoms = allSymptoms,
            Age = age,
            Gender = session.Patient.Gender,
            PreviousQuestions = previousQuestions,
            QuestionsAsked = previousQuestions.Count
        };
        var analysis = await _analysisService.AnalyzeSymptomsAsync(
            analysisRequest);
        

        var patientMessage = new Healthcare.Domain.Entities.ChatMessage
        {
            MessageType = "Answer",
            ChatSessionId = session.ChatSessionId,
            SenderType = "Patient",
            MessageText = request.PatientAnswer

        };

        var assistantMessage = new Healthcare.Domain.Entities.ChatMessage
        {
            MessageType = analysis.MissingInformation.Any()
    ? "Question"
    : "Summary",
            ChatSessionId = session.ChatSessionId,
            SenderType = "Assistant",
            MessageText = analysis.MissingInformation.FirstOrDefault()
                ?? analysis.InitialAssessment
        };

        _context.ChatMessages.AddRange(patientMessage, assistantMessage);

        if (analysis.AgentDecision == "Complete" ||
     analysis.AgentDecision == "Escalate")
        {
            session.Summary = analysis.DoctorSummary;
            session.Status = "Completed";
        }
       
        await _context.SaveChangesAsync();

        return new SymptomConversationResponse
        {
            NextQuestion = analysis.AgentDecision == "Ask Question"
         ? analysis.MissingInformation.FirstOrDefault() ?? string.Empty
         : string.Empty,

            IsInformationComplete =
         analysis.AgentDecision == "Complete" ||
         analysis.AgentDecision == "Escalate",

            Analysis = analysis.AgentDecision == "Complete" ||
                analysis.AgentDecision == "Escalate"
         ? analysis
         : null
        };
    }
}