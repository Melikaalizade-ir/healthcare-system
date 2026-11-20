namespace Healthcare.Domain.Entities;

public class Specialty
{
    public int SpecialtyId { get; set; }

    public string SpecialtyName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<DoctorSpecialty> DoctorSpecialties { get; set; } = new List<DoctorSpecialty>();
}