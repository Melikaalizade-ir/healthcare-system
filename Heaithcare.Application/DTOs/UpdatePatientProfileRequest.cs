namespace Healthcare.Application.DTOs;

public class UpdatePatientProfileRequest
{
    public DateOnly? BirthDate { get; set; }
    public string? Gender { get; set; }
    public string? BloodType { get; set; }
    public string? Address { get; set; }
}