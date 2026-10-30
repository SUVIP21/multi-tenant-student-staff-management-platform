using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentStaffManagementSystem.Models;

namespace StudentStaffManagementSystem.Services;

/// <summary>
/// Creates JSON Web Tokens (JWTs) after successful login.
///
/// The JWT carries information about the authenticated user:
/// - User ID
/// - Email
/// - Role
/// - Institution/Tenant ID
///
/// Controllers can later use these claims to enforce:
/// 1. Authentication
/// 2. Role-based access control
/// 3. Multi-tenant isolation
/// </summary>
public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(ApplicationUser user)
    {
        string key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT key is missing.");

        string issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT issuer is missing.");

        string audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT audience is missing.");

        int expiryMinutes =
            int.TryParse(_configuration["Jwt:ExpiryMinutes"], out int minutes)
                ? minutes
                : 120;

        // Claims are pieces of information about the authenticated user.
        var claims = new List<Claim>
        {
            // Unique user identifier.
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            // User email.
            new Claim(
                ClaimTypes.Name,
                user.Email),

            // User role.
            // ASP.NET Core's [Authorize(Roles = "...")] uses this claim.
            new Claim(
                ClaimTypes.Role,
                user.Role),

            // Institution/Tenant identifier.
            // This is extremely important for our multi-tenant design.
            new Claim(
                "InstitutionId",
                user.InstitutionId.ToString())
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}