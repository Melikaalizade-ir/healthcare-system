namespace Healthcare.Application.DTOs;

public class SymptomConversationResponse
{
    public string NextQuestion { get; set; } = string.Empty;

    public bool IsInformationComplete { get; set; }

    public SymptomAnalysisResponse? Analysis { get; set; }
}