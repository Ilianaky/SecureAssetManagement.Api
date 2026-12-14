using SecureAssetManagement.Api.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureAssetManagement.Api.Data;
using SecureAssetManagement.Api.Models;
using SecureAssetManagement.Api.Services;

namespace SecureAssetManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;

    public AuthController(
        AppDbContext context,
        AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .AnyAsync(u => u.Username == request.Username ||
                           u.Email == request.Email);

        if (existingUser)
        {
            return Conflict(new
            {
                message = "Username or email already exists."
            });
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _authService.HashPassword(
            user,
            request.Password
        );

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            message = "User registered successfully.",
            user.Id,
            user.Username,
            user.Email,
            user.Role
        });
    }
}