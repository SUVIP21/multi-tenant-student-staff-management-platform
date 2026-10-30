namespace StudentStaffManagementSystem.DTOs;

/// <summary>
/// Returned after successful authentication.
/// 
/// The frontend stores the JWT and sends it with future
/// protected API requests.
/// </summary>
public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public int UserId { get; set; }

    public int InstitutionId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}