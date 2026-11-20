namespace Healthcare.Domain.Entities;

public class DoctorSpecialty
{
    public int DoctorId { get; set; }

    public int SpecialtyId { get; set; }

    public DoctorProfile Doctor { get; set; } = null!;

    public Specialty Specialty { get; set; } = null!;
}