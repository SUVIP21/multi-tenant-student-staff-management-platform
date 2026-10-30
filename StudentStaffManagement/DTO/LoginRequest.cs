namespace StudentStaffManagementSystem.DTOs;

/// <summary>
/// Data sent by the frontend when a user attempts to log in.
/// 
/// We deliberately use a DTO rather than accepting the entire
/// ApplicationUser model from the client.
/// 
/// This prevents the client from submitting fields such as:
/// - UserId
/// - InstitutionId
/// - Role
/// - PasswordHash
/// - Status
/// 
/// Those values must be controlled by the server.
/// </summary>
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}