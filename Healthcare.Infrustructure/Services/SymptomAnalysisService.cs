using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using System.Text.Json;

namespace Healthcare.Infrastructure.Services;

public class SymptomAnalysisService : ISymptomAnalysisService
{
    private readonly GeminiService _geminiService;
    private readonly IHealthcareAgentService _healthcareAgentService;

    public SymptomAnalysisService(
     GeminiService geminiService,
     IHealthcareAgentService healthcareAgentService)
    {
        _geminiService = geminiService;
        _healthcareAgentService = healthcareAgentService;
    }

    public async Task<SymptomAnalysisResponse> AnalyzeSymptomsAsync(
        SymptomAnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Symptoms))
            throw new ArgumentException("Symptoms cannot be empty.");

        var prompt = $"""
You are an initial health assessment assistant in a healthcare platform.

Analyze the patient's information and return a JSON object
with exactly these properties:
- InitialAssessment
- PossibleSpecialty
- UrgencyLevel
- MissingInformation
- DoctorSummary

Patient information:
Symptoms: {request.Symptoms}
Age: {request.Age}
Gender: {request.Gender}
Medical history: {request.MedicalHistory}
Current medications: {request.CurrentMedications}

Rules:
- Do not provide a definitive diagnosis.
- Do not prescribe medication or dosages.
- Identify warning signs that may require emergency care.
- If emergency symptoms are reported, advise immediate emergency care.
- Ask only relevant questions about missing information.
- Do not assume information that the patient has not provided.
- Use clear and medically appropriate language.

DoctorSummary must contain:
- Patient's reported symptoms.
- Duration and severity, if provided.
- Relevant medical history.
- Current medications.
- Important warning signs.
- Information that is still missing.

If information is incomplete, include the missing details in MissingInformation.
Do not claim that the assessment is complete when important information is missing.
Return only valid JSON without Markdown.
""";

        var aiResponse = await _geminiService.SendMessageAsync(prompt);

        var result = JsonSerializer.Deserialize<SymptomAnalysisResponse>(
            aiResponse,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (result == null)
            throw new InvalidOperationException(
                "Invalid symptom analysis response.");

        var missingInformation = result.MissingInformation.FirstOrDefault() ?? "";

        var warningSign = "";

        var agentResponse = await _healthcareAgentService.GetDecisionAsync(
     request.Symptoms,
     missingInformation,
     warningSign,
     request.PreviousQuestions,
     request.QuestionsAsked);
        result.AgentDecision = agentResponse.Decision;
        if (agentResponse.Decision == "Ask Question")
        {
            result.MissingInformation = new List<string>
    {
        agentResponse.Question
    };
        }

        if (agentResponse.Decision == "Emergency")
        {
            result.UrgencyLevel = "Emergency";
        }

        if (agentResponse.Decision == "Complete")
        {
            result.DoctorSummary = agentResponse.Summary;
        }
        if (agentResponse.Decision == "Escalate")
        {
            result.UrgencyLevel = "Doctor Review Required";
            result.DoctorSummary = agentResponse.Summary;
        }

        return result;
    }
}