using Healthcare.Application.DTOs;
using Healthcare.Application.Interfaces;
using Healthcare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Healthcare.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    private string GenerateJwtToken(User user, string roleName)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        var key = Encoding.UTF8.GetBytes(
            jwtSettings["Key"]!
        );

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, roleName)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                double.Parse(jwtSettings["ExpiresInMinutes"]!)
            ),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .AnyAsync(u => u.Email == request.Email);

        if (existingUser)
            throw new Exception("This email is already registered.");

        var patientRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.RoleName == "Patient");

        if (patientRole == null)
            throw new Exception("Patient role not found.");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            PhoneNumber = request.PhoneNumber,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        var userRole = new UserRole
        {
            UserId = user.UserId,
            RoleId = patientRole.RoleId
        };

        var patientProfile = new PatientProfile
        {
            PatientId = user.UserId
        };
        var medicalRecord = new MedicalRecord
        {
            PatientId = user.UserId,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = DateTime.UtcNow
        };
        _context.UserRoles.Add(userRole);
        _context.PatientProfiles.Add(patientProfile);
        _context.MedicalRecords.Add(medicalRecord);

        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            Token = GenerateJwtToken(user, patientRole.RoleName),
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = patientRole.RoleName
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
            throw new Exception("Invalid email or password.");

        if (!user.IsActive)
            throw new Exception("This account is inactive.");

        bool passwordValid = BCrypt.Net.BCrypt.Verify(
            request.Password,
            user.PasswordHash
        );

        if (!passwordValid)
            throw new Exception("Invalid email or password.");

        var role = user.UserRoles
            .Select(ur => ur.Role.RoleName)
            .FirstOrDefault();

        if (role == null)
            throw new Exception("User has no assigned role.");

        return new AuthResponse
        {
            Token = GenerateJwtToken(user, role),
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = role
        };
    }
}