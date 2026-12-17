using System.ComponentModel.DataAnnotations;

namespace Healthcare.Application.DTOs;

public class SymptomFollowUpRequest
{
    [Required]
    public int ChatSessionId { get; set; }
    [Required]
    public string Question { get; set; } = string.Empty;

    [Required]
    public string PatientAnswer { get; set; } = string.Empty;
}