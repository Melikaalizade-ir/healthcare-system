using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Patient")]
public class MedicalRecordsController : ControllerBase
{
    private readonly IMedicalRecordService _medicalRecordService;

    public MedicalRecordsController(IMedicalRecordService medicalRecordService)
    {
        _medicalRecordService = medicalRecordService;
    }

    [HttpGet("my-record")]
    public async Task<IActionResult> GetMyMedicalRecord()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var patientId))
            return Unauthorized();

        var record = await _medicalRecordService.GetMyMedicalRecordAsync(patientId);

        if (record == null)
            return NotFound("Medical record not found.");

        return Ok(record);
    }
    [HttpPost("my-record/entries")]
    public async Task<IActionResult> AddMedicalRecordEntry(
    [FromBody] CreateMedicalRecordEntryRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var patientId))
            return Unauthorized();

        var result = await _medicalRecordService.AddMedicalRecordEntryAsync(
            patientId,
            request
        );

        if (!result)
            return NotFound("Medical record not found.");

        return Ok("Medical record entry added successfully.");
    }
}