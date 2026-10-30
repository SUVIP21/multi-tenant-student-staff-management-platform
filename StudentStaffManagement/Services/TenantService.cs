using System.Security.Claims;

namespace StudentStaffManagementSystem.Services;

/// <summary>
/// Reads the current user's institution/tenant from the JWT.
///
/// Multi-tenancy is one of the key requirements of this project.
/// 
/// The important principle is:
///
///     USER → JWT → InstitutionId → DATABASE QUERY
///
/// Controllers should never trust an InstitutionId supplied by
/// the browser when deciding which tenant's data to access.
/// </summary>
public class TenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <summary>
    /// Gets the institution ID of the currently authenticated user.
    /// </summary>
    public int GetCurrentInstitutionId()
    {
        ClaimsPrincipal? user =
            _httpContextAccessor.HttpContext?.User;

        if (user == null || user.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException(
                "No authenticated user was found.");
        }

        string? institutionClaim =
            user.FindFirst("InstitutionId")?.Value;

        if (!int.TryParse(institutionClaim, out int institutionId))
        {
            throw new UnauthorizedAccessException(
                "The authenticated user does not have a valid institution.");
        }

        return institutionId;
    }

    /// <summary>
    /// Gets the current authenticated user's database ID.
    /// </summary>
    public int GetCurrentUserId()
    {
        ClaimsPrincipal? user =
            _httpContextAccessor.HttpContext?.User;

        string? userIdClaim =
            user?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId))
        {
            throw new UnauthorizedAccessException(
                "The authenticated user does not have a valid user ID.");
        }

        return userId;
    }

    /// <summary>
    /// Gets the current user's role.
    /// </summary>
    public string GetCurrentRole()
    {
        ClaimsPrincipal? user =
            _httpContextAccessor.HttpContext?.User;

        return user?.FindFirst(ClaimTypes.Role)?.Value
            ?? string.Empty;
    }
}