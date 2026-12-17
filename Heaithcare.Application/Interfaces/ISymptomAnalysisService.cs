using Healthcare.Application.DTOs;

namespace Healthcare.Application.Interfaces;

public interface ISymptomAnalysisService
{
    Task<SymptomAnalysisResponse> AnalyzeSymptomsAsync(
        SymptomAnalysisRequest request);
}