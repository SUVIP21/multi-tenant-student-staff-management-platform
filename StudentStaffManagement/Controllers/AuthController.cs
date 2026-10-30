using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentStaffManagementSystem.Data;
using StudentStaffManagementSystem.DTOs;
using StudentStaffManagementSystem.Services;

namespace StudentStaffManagementSystem.Controllers;

/// <summary>
/// Handles authentication.
///
/// The frontend sends an email/password combination.
/// 
/// If valid:
///     1. User is found in MySQL.
///     2. Password hash is verified.
///     3. JWT is generated.
///     4. JWT is returned to the frontend.
///
/// The JWT is then used for protected API requests.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordService _passwordService;
    private readonly JwtService _jwtService;
    private readonly AuditService _auditService;

    public AuthController(
        AppDbContext context,
        PasswordService passwordService,
        JwtService jwtService,
        AuditService auditService)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtService = jwtService;
        _auditService = auditService;
    }

    /// <summary>
    /// Logs a user into the system.
    ///
    /// This endpoint is intentionally anonymous because
    /// the user needs to authenticate before receiving a JWT.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request)
    {
        // Basic validation.
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Email and password are required."
            });
        }

        // Email comparison is case-insensitive.
        string email = request.Email.Trim().ToLower();

        // Find the user in the database.
        var user = await _context.ApplicationUser
            .FirstOrDefaultAsync(u =>
                u.Email.ToLower() == email);

        // We deliberately return the same message whether the
        // email does not exist or the password is incorrect.
        // This avoids unnecessarily revealing which accounts exist.
        if (user == null ||
            !_passwordService.VerifyPassword(
                request.Password,
                user.PasswordHash))
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        // Deactivated users must not be allowed to log in.
        if (!string.Equals(
                user.Status,
                "Active",
                StringComparison.OrdinalIgnoreCase))
        {
            return Unauthorized(new
            {
                message = "This account is not active."
            });
        }

        // Generate the JWT containing:
        // UserId + Role + InstitutionId.
        string token = _jwtService.GenerateToken(user);

        return Ok(new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            InstitutionId = user.InstitutionId,
            Email = user.Email,
            Role = user.Role
        });
    }

    /// <summary>
    /// Simple protected endpoint used to confirm that
    /// authentication is working.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            message = "You are authenticated.",
            userId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,

            email = User.Identity?.Name,

            role = User.FindFirst(
                System.Security.Claims.ClaimTypes.Role)?.Value,

            institutionId = User.FindFirst(
                "InstitutionId")?.Value
        });
    }
}