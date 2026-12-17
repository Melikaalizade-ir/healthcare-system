using Healthcare.Application.DTOs;

namespace Healthcare.Application.Interfaces;

public interface ISymptomConversationService
{
    Task<SymptomConversationResponse> ProcessAnswerAsync(
        int patientId,
        SymptomFollowUpRequest request);
}