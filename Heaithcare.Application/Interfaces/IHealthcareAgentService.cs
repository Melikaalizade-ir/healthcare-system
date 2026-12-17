using Healthcare.Application.DTOs;
using System.Collections.Generic;
namespace Healthcare.Application.Interfaces;
public interface IHealthcareAgentService
{
    Task<HealthcareAgentResponse> GetDecisionAsync(
        string symptoms,
        string missingInformation,
        string warningSign,
        List<string> previousQuestions,
        int questionsAsked
    );
}