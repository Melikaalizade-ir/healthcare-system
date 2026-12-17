using System.Security.Claims;
using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Patient")]
public class PatientsController : ControllerBase
{
    private readonly IPatientProfileService _patientProfileService;

    public PatientsController(IPatientProfileService patientProfileService)
    {
        _patientProfileService = patientProfileService;
    }

    [HttpGet("my-profile")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var profile = await _patientProfileService.GetMyProfileAsync(userId);

        if (profile == null)
            return NotFound("Patient profile not found.");

        return Ok(profile);
    }

    [HttpPut("my-profile")]
    public async Task<IActionResult> UpdateMyProfile(
        [FromBody] UpdatePatientProfileRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var updated = await _patientProfileService.UpdateMyProfileAsync(
            userId, request);

        if (!updated)
            return NotFound("Patient profile not found.");

        return Ok("Patient profile updated successfully.");
    }
}
