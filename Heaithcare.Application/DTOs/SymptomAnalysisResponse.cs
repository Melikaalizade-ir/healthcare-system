namespace Healthcare.Application.DTOs;

public class SymptomAnalysisResponse
{
    public int ChatSessionId { get; set; }
    public string InitialAssessment { get; set; } = string.Empty;

    public string PossibleSpecialty { get; set; } = string.Empty;

    public string UrgencyLevel { get; set; } = string.Empty;

    public List<string> MissingInformation { get; set; } = new();

    public string DoctorSummary { get; set; } = string.Empty;
    public string AgentDecision { get; set; } = string.Empty;
}