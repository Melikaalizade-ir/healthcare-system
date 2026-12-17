using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.DTOs;

public class SymptomAnalysisRequest
{
    [Required]
    public string Symptoms { get; set; } = string.Empty;

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? MedicalHistory { get; set; }

    public string? CurrentMedications
    {
        get; set;
    }
    public List<string> PreviousQuestions { get; set; } = new();
    public int QuestionsAsked { get; set; }
}