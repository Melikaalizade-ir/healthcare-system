using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Services;

public class PatientProfileService : IPatientProfileService
{
    private readonly ApplicationDbContext _context;

    public PatientProfileService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PatientProfileResponse?> GetMyProfileAsync(int userId)
    {
        var patient = await _context.PatientProfiles
            .Include(p => p.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PatientId == userId);

        if (patient == null)
            return null;

        return new PatientProfileResponse
        {
            PatientId = patient.PatientId,
            FullName = patient.User.FullName,
            Email = patient.User.Email,
            PhoneNumber = patient.User.PhoneNumber,
            BirthDate = patient.BirthDate,
            Gender = patient.Gender,
            BloodType = patient.BloodType,
            Address = patient.Address
        };
    }

    public async Task<bool> UpdateMyProfileAsync(
        int userId,
        UpdatePatientProfileRequest request)
    {
        var patient = await _context.PatientProfiles
            .FirstOrDefaultAsync(p => p.PatientId == userId);

        if (patient == null)
            return false;

        patient.BirthDate = request.BirthDate;
        patient.Gender = request.Gender;
        patient.BloodType = request.BloodType;
        patient.Address = request.Address;

        await _context.SaveChangesAsync();

        return true;
    }
}