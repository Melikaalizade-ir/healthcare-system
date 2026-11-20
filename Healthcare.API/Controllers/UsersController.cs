using Healthcare.Application.DTOs;
using Healthcare.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Healthcare.Application.DTOs;

namespace Healthcare.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users
            .Select(u => new
            {
                u.UserId,
                u.FullName,
                u.Email,
                u.PhoneNumber,
                u.CreatedAt,
                u.IsActive
            })
            .ToListAsync();

        return Ok(users);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _context.Users
            .Where(u => u.UserId == id)
            .Select(u => new
            {
                u.UserId,
                u.FullName,
                u.Email,
                u.PhoneNumber,
                u.CreatedAt,
                u.IsActive
            })
            .FirstOrDefaultAsync();

        if (user == null)
        {
            return NotFound(new
            {
                Message = "User not found."
            });
        }

        return Ok(user);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(
    int id,
    [FromBody] UpdateUserRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id);

        if (user == null)
        {
            return NotFound(new
            {
                Message = "User not found."
            });
        }

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == request.Email && u.UserId != id);

        if (emailExists)
        {
            return Conflict(new
            {
                Message = "This email is already registered."
            });
        }

        user.FullName = request.FullName;
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "User updated successfully.",
            UserId = user.UserId,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber
        });
    }
    [HttpPatch("{id}/deactivate")]
    public async Task<IActionResult> DeactivateUser(int id)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.UserId == id);

        if (user == null)
        {
            return NotFound(new
            {
                Message = "User not found."
            });
        }

        if (!user.IsActive)
        {
            return BadRequest(new
            {
                Message = "User is already inactive."
            });
        }

        user.IsActive = false;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "User deactivated successfully.",
            UserId = user.UserId,
            IsActive = user.IsActive
        });
    }
    

}