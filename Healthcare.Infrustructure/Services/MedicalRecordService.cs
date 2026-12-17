using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Healthcare.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly ApplicationDbContext _context;

    public MedicalRecordService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MedicalRecordResponse?> GetMyMedicalRecordAsync(int patientId)
    {
        var record = await _context.MedicalRecords
            .AsNoTracking()
            .Include(m => m.Entries)
            .FirstOrDefaultAsync(m => m.PatientId == patientId);

        if (record == null)
            return null;

        return new MedicalRecordResponse
        {
            MedicalRecordId = record.MedicalRecordId,
            CreatedAt = record.CreatedAt,
            LastUpdatedAt = record.LastUpdatedAt,

            Entries = record.Entries
                .OrderByDescending(e => e.RecordedAt)
                .Select(e => new MedicalRecordEntryResponse
                {
                    EntryId = e.EntryId,
                    EntryType = e.EntryType,
                    Title = e.Title,
                    Description = e.Description,
                    RecordedAt = e.RecordedAt
                })
                .ToList()
        }; }
        public async Task<bool> AddMedicalRecordEntryAsync(
    int patientId,
    CreateMedicalRecordEntryRequest request)
    {
        var record = await _context.MedicalRecords
            .FirstOrDefaultAsync(m => m.PatientId == patientId);

        if (record == null)
            return false;

        var entry = new MedicalRecordEntry
        {
            MedicalRecordId = record.MedicalRecordId,
            EntryType = request.EntryType,
            Title = request.Title,
            Description = request.Description,
            RecordedAt = DateTime.UtcNow
        };

        _context.MedicalRecordEntries.Add(entry);

        record.LastUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}